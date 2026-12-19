using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using System.Text.Json;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

record Question(string? Text);
record Card(string Topic, string Answer, string Link);

sealed partial class Tutor : IDisposable
{
    private readonly InferenceSession session;
    private readonly Dictionary<string,long> vocab;
    private readonly (Card Card,float[] Vector)[] entries;
    private readonly object gate = new();

    public Tutor()
    {
        var root = AppContext.BaseDirectory;
        var dir = Path.Combine(root, "Model");
        Verify(Path.Combine(dir, "model.onnx"), "AFDB6F1A0E45B715D0BB9B11772F032C399BABD23BFC31FED1C170AFC848BDB1");
        Verify(Path.Combine(dir, "vocab.txt"), "07ECED375CEC144D27C900241F3E339478DEC958F92FDDBC551F295C992038A3");
        vocab = File.ReadLines(Path.Combine(dir, "vocab.txt"))
            .Select((word,i) => (word,i)).ToDictionary(t => t.word,t => (long)t.i);
        using var options = new Microsoft.ML.OnnxRuntime.SessionOptions { IntraOpNumThreads = 2, InterOpNumThreads = 1 };
        session = new InferenceSession(Path.Combine(dir, "model.onnx"), options);
        var cards = JsonSerializer.Deserialize<Card[]>(File.ReadAllText(Path.Combine(root,"Tutor.json")))!;
        entries = cards.Select(c => (c, Embed(c.Topic))).ToArray();
    }

    private static void Verify(string file, string expected)
    {
        using var stream = File.OpenRead(file);
        if (Convert.ToHexString(SHA256.HashData(stream)) != expected)
            throw new InvalidDataException("Invalid tutor assets. Run prepare-model.ps1 again.");
    }

    [GeneratedRegex(@"[a-z0-9]+|[^\sa-z0-9]")]
    private static partial Regex Words();

    // Greedy WordPiece with a bounded English input and one unpadded sequence.
    private long[] Tokens(string text)
    {
        var ids = new List<long> { vocab["[CLS]"] };
        foreach (Match match in Words().Matches(text.ToLowerInvariant()))
        {
            var word = match.Value;
            var start = 0;
            var pieces = new List<long>();
            while (start < word.Length && word.Length <= 100)
            {
                var end = word.Length;
                long id = 0;
                while (end > start && !vocab.TryGetValue((start == 0 ? "" : "##") + word[start..end], out id)) end--;
                if (end == start) break;
                pieces.Add(id);
                start = end;
            }
            if (start < word.Length) ids.Add(vocab["[UNK]"]);
            else ids.AddRange(pieces);
            if (ids.Count >= 95) break;
        }
        return [..ids.Take(95), vocab["[SEP]"]];
    }

    private float[] Embed(string text)
    {
        var ids = Tokens(text);
        int[] shape = [1, ids.Length];
        NamedOnnxValue Input(string name, long[] data) =>
            NamedOnnxValue.CreateFromTensor(name, new DenseTensor<long>(data, shape));
        using var outputs = session.Run(new[] {
            Input("input_ids",ids), Input("attention_mask",Enumerable.Repeat(1L,ids.Length).ToArray()),
            Input("token_type_ids",new long[ids.Length])
        });
        var hidden = outputs.First().AsTensor<float>();
        var vector = new float[hidden.Dimensions[2]];
        for (int t=0; t<ids.Length; t++)
            for (int j=0; j<vector.Length; j++) vector[j] += hidden[0,t,j];
        var norm = MathF.Sqrt(vector.Sum(x=>x*x));
        return vector.Select(x=>x/norm).ToArray();
    }

    public Card? Ask(string text)
    {
        lock (gate)
        {
            var query = Embed(text);
            var best = entries.Select(e => (e.Card, Score:e.Vector.Zip(query,(x,y)=>x*y).Sum()))
                .MaxBy(e=>e.Score);
            return best.Score >= 0.31f ? best.Card : null;
        }
    }
    public void Dispose() => session.Dispose();
}


static class TutorEndpoints
{
    public static void MapTutor(this WebApplication app)
    {
        var slots = new SemaphoreSlim(2);
        app.MapPost("/assistant", (Question question, HttpContext context) =>
        {
            if (string.IsNullOrWhiteSpace(question.Text) || question.Text.Length > 300) return Results.BadRequest();
            if (!slots.Wait(0)) return Results.StatusCode(429);
            try
            {
                var tutor = context.RequestServices.GetRequiredService<Tutor>();
                return Results.Ok(new { match = tutor.Ask(question.Text) });
            }
            catch (IOException) { return Results.StatusCode(503); }
            finally { slots.Release(); }
        }).WithMetadata(new Microsoft.AspNetCore.Mvc.RequestSizeLimitAttribute(4096));
    }
}
