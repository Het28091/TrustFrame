var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(server =>
{
    server.AddServerHeader = false;
    server.Limits.MaxRequestBodySize = 4096;
    server.ListenLocalhost(5186);
});
builder.Services.AddSingleton<Tutor>();
builder.Configuration["AllowedHosts"] = "localhost;127.0.0.1;[::1]";
var app = builder.Build();
app.Use(async (context, next) =>
{
    context.Response.Headers.ContentSecurityPolicy = "default-src 'self'; object-src 'none'; base-uri 'none'; frame-ancestors 'none'";
    context.Response.Headers.XContentTypeOptions = "nosniff";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    context.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    context.Response.Headers.CacheControl = "no-store";
    context.Response.Headers.XFrameOptions = "DENY";
    await next();
});
app.UseStaticFiles();
app.MapGet("/", () => Results.Redirect("/course/index.html"));
app.MapTutor();
app.Run();
