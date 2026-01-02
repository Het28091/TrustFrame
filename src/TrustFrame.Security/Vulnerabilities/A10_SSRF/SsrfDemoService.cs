using System.Net.Http;
using TrustFrame.Core.Enums;
using TrustFrame.Core.Interfaces;

namespace TrustFrame.Security.Vulnerabilities.A10_SSRF;

public class SsrfDemoService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ISecurityModeService _securityModeService;

    public SsrfDemoService(IHttpClientFactory httpClientFactory, ISecurityModeService securityModeService)
    {
        _httpClientFactory = httpClientFactory;
        _securityModeService = securityModeService;
    }

    public async Task<string> FetchUrlAsync(string url)
    {
        var isSecure = _securityModeService.IsSecureMode(VulnerabilityType.A10_SSRF);
        
        if (isSecure)
        {
            // SECURE: Validate URL
            if (!url.StartsWith("https://"))
            {
                return "Security Error: Only HTTPS URLs are allowed.";
            }

            var uri = new Uri(url);
            // Block local/private IPs
            if (uri.Host == "localhost" || uri.Host == "127.0.0.1" || uri.Host.StartsWith("192.168."))
            {
                return "Security Error: Access to internal network addresses is prohibited.";
            }
        }

        // SIMULATED INTERNAL ENDPOINT for the Lab
        if (url.Trim().ToLower() == "http://localhost:5000/internal-flag")
        {
            return "Response 200 OK: [INTERNAL_SERVICE] Secret Data: FLAG{INTERNAL_SCOUT_99}";
        }

        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(5);
            
            // In a real SSRF, an attacker might hit http://localhost:5000/admin or metadata services.
            var response = await client.GetAsync(url);
            return $"Response Status: {response.StatusCode} (Fetched {url})";
        }
        catch (Exception ex)
        {
            return $"Error fetching URL: {ex.Message}";
        }
    }
}
