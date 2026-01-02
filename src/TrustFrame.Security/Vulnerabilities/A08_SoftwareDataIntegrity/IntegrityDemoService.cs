using System.Text.Json;
using TrustFrame.Core.Enums;
using TrustFrame.Core.Interfaces;

namespace TrustFrame.Security.Vulnerabilities.A08_SoftwareDataIntegrity;

public class IntegrityDemoService
{
    private readonly ISecurityModeService _securityModeService;

    public IntegrityDemoService(ISecurityModeService securityModeService)
    {
        _securityModeService = securityModeService;
    }

    public string SerializeUser(UserSession session)
    {
        return JsonSerializer.Serialize(session);
    }

    public UserSession? DeserializeUser(string json)
    {
        var isSecure = _securityModeService.IsSecureMode(VulnerabilityType.A08_SoftwareDataIntegrity);

        try
        {
            var session = JsonSerializer.Deserialize<UserSession>(json);
            if (session == null) return null;

            if (isSecure)
            {
                // SECURE: We ignore the 'IsAdmin' flag from the untrusted JSON 
                // and would normally re-verify from the database or a signed token.
                // For this demo, we'll just force it to false if it came from the "untrusted" wire.
                session.IsAdmin = false; 
                session.Message = "Integrity Check: Role reset to User (Secure).";
            }
            else
            {
                // VULNERABLE: We blindly trust the 'IsAdmin' flag in the JSON.
                if (session.IsAdmin)
                {
                    session.Message = "Elevation Successful: You are now an ADMIN (Vulnerable). FLAG: FLAG{INTEGRITY_COMPROMISED}";
                }
            }

            return session;
        }
        catch
        {
            return null;
        }
    }
}

public class UserSession
{
    public string Username { get; set; } = string.Empty;
    public bool IsAdmin { get; set; }
    public string? Message { get; set; }
}
