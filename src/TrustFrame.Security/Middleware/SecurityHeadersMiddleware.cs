using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace TrustFrame.Security.Middleware;

public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Security Headers
        
        // Prevent MIME-type sniffing
        if (!context.Response.Headers.ContainsKey("X-Content-Type-Options"))
        {
            context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
        }

        // Prevent clickjacking
        if (!context.Response.Headers.ContainsKey("X-Frame-Options"))
        {
            context.Response.Headers.Append("X-Frame-Options", "DENY");
        }

        // Control referrer information
        if (!context.Response.Headers.ContainsKey("Referrer-Policy"))
        {
            context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
        }

        // Basic Content Security Policy (CSP)
        // Note: CSP is complex and site-specific. This is a strict baseline.
        // It might need adjustment for Blazor (which needs 'unsafe-eval' or 'wasm-unsafe-eval' usually)
        if (!context.Response.Headers.ContainsKey("Content-Security-Policy"))
        {
             // Allowing 'self' and standard Blazor requirements. 
             // Ideally, you would refine this further.
            context.Response.Headers.Append("Content-Security-Policy", 
                "default-src 'self'; " + 
                "script-src 'self' 'unsafe-inline' 'unsafe-eval' https://cdnjs.cloudflare.com; " + 
                "style-src 'self' 'unsafe-inline'; " + 
                "img-src 'self' data:; " + 
                "font-src 'self' data:; " + 
                "connect-src 'self' ws: wss:; " + 
                "object-src 'none'; " + 
                "base-uri 'self'; " + 
                "form-action 'self'; " + 
                "frame-ancestors 'none';");
        }

        // Enforce HTTPS
        if (!context.Response.Headers.ContainsKey("Strict-Transport-Security"))
        {
            context.Response.Headers.Append("Strict-Transport-Security", "max-age=31536000; includeSubDomains");
        }

        await _next(context);
    }
}
