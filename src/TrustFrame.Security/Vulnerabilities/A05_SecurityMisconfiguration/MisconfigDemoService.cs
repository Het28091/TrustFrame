using System.Collections;
using Microsoft.Extensions.Configuration;
using TrustFrame.Core.Enums;
using TrustFrame.Core.Interfaces;

namespace TrustFrame.Security.Vulnerabilities.A05_SecurityMisconfiguration;

public class MisconfigDemoService
{
    private readonly ISecurityModeService _securityModeService;
    private readonly IConfiguration _configuration;

    public MisconfigDemoService(
        ISecurityModeService securityModeService,
        IConfiguration configuration)
    {
        _securityModeService = securityModeService;
        _configuration = configuration;
    }

    public SystemStatusResult GetSystemStatus()
    {
        var isSecure = _securityModeService.IsSecureMode(VulnerabilityType.A05_SecurityMisconfiguration);

        var result = new SystemStatusResult
        {
            Status = "Online",
            ServerTime = DateTime.UtcNow,
            Version = "1.0.0"
        };

        if (!isSecure)
        {
            // VULNERABLE: Expose detailed system information and environment variables
            // This simulates a "Debug Page" left enabled in production.
            result.EnvironmentVariables = new Dictionary<string, string>();
            
            // In a real exploit, this might leak AWS keys or connection strings.
            // We'll simulate leaking some "safe" but sensitive-looking vars.
            result.EnvironmentVariables.Add("ASPNETCORE_ENVIRONMENT", Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production");
            result.EnvironmentVariables.Add("DB_CONNECTION_STRING", _configuration.GetConnectionString("DefaultConnection") ?? "SensitiveConnectionStringRedacted");
            result.EnvironmentVariables.Add("INTERNAL_API_FLAG", "FLAG{CONFIG_ERROR_EXPOSED}"); // The Flag!
            result.EnvironmentVariables.Add("SECRET_KEY", "ThisShouldNotBeVisible123!");
            result.EnvironmentVariables.Add("OS_VERSION", Environment.OSVersion.ToString());
            
            result.IsDebugEnabled = true;
        }
        else
        {
            // SECURE: Return only necessary operational status
            result.IsDebugEnabled = false;
        }

        return result;
    }
}

public class SystemStatusResult
{
    public string Status { get; set; } = string.Empty;
    public DateTime ServerTime { get; set; }
    public string Version { get; set; } = string.Empty;
    public bool IsDebugEnabled { get; set; }
    public Dictionary<string, string>? EnvironmentVariables { get; set; }
}
