# TrustFrame

**Practice secure .NET development with local, interactive exercises.** Review a fictional pull request, correct a policy, investigate a missed alert, and track how often you get a decision right on the first try.

TrustFrame runs on localhost. The guided course needs no account, database or cloud AI service. After setup, the lessons and assistant work offline.

[Setup and troubleshooting](HOW_TO_RUN.md) · [Architecture](ARCHITECTURE.md) · [Security](SECURITY.md) · [Course guide](INFO.md)

![TrustFrame course showing the ownership check in a private file lookup](docs/desktop.png)

[Phone layout](docs/phone.png) · [Tablet layout](docs/tablet.png)

## Quick start

On Windows with the .NET 10 SDK, PowerShell and curl installed, run the following in PowerShell.

```powershell
git clone https://github.com/Het28091/TrustFrame.git
Set-Location TrustFrame
.\prepare-model.ps1
dotnet run --project src/TrustFrame.Course
```

Open [localhost:5186](http://localhost:5186/). Keep the terminal open and press Ctrl+C to stop. The setup script downloads a pinned model and vocabulary and checks their SHA-256 digests. The first build restores NuGet packages.

If you already have the Windows package, extract the **entire** archive and run `TrustFrame.Course.exe` from its folder.

## What you can practice

| Area | Activity |
| --- | --- |
| [OWASP Top 10 2025](https://owasp.org/Top10/2025/) | Compare ten pairs of illustrative C# excerpts, trace outcomes and answer knowledge checks. |
| Code review | Review three changes, identify lines that need work and select a revision. |
| Fix the code | Edit four Boolean policies and test each against eight input combinations. |
| Incident investigation | Interpret two fictional incident timelines and decide how to contain and recover. |
| Secure SDLC | Follow a clinic feature through seven stages from requirements to maintenance. |
| Skill assessment | Compare completion, first-pass accuracy and attempts, then revisit a missed exercise. |
| AI assistant | Ask an English question and retrieve a reviewed answer with a link to related material. |

On smaller screens open **Menu** to change areas and use the activity picker to switch exercises. Progress stays in the current browser profile and origin. Use the same localhost address each time.

## Development

```powershell
dotnet build -c Release
dotnet package list --vulnerable --include-transitive
```

With the course running, install Node.js and Google Chrome and run the browser suite in another terminal.

```powershell
npm ci
npm test
```

The suite uses isolated browser contexts. It checks response headers, request validation, responsive navigation, lessons, grading, retries, saved scores and local AI matching. The supplemental Blazor labs and sample API are separate development projects. Keep them isolated and use fictional data only.

## License and attribution

TrustFrame source is available under the [MIT license](LICENSE). OWASP publishes the [Top 10](https://owasp.org/Top10/2025/) used to organize the curriculum. The local assistant uses [Xenova’s quantized MiniLM conversion](https://huggingface.co/Xenova/all-MiniLM-L6-v2/tree/751bff37182d3f1213fa05d7196b954e230abad9) under Apache 2.0 through [ONNX Runtime](https://github.com/microsoft/onnxruntime). Model files and build outputs are downloaded or generated locally.
