using TrustFrame.Core.Enums;
using TrustFrame.Core.Interfaces;

namespace TrustFrame.Security.Vulnerabilities.A09_SecurityLoggingFailures;

public class LoggingDemoService
{
    private readonly ISecurityEventLogger _eventLogger;
    private readonly ISecurityModeService _securityModeService;

    public LoggingDemoService(ISecurityEventLogger eventLogger, ISecurityModeService securityModeService)
    {
        _eventLogger = eventLogger;
        _securityModeService = securityModeService;
    }

    public async Task<string> AttemptHackAsync(int attemptCount)
    {
        var isSecure = _securityModeService.IsSecureMode(VulnerabilityType.A09_SecurityLoggingFailures);

        if (attemptCount >= 5)
        {
            return "SUCCESS: Perimeter breached! FLAG: FLAG{I_AM_INVISIBLE}";
        }

        if (isSecure)
        {
            // SECURE: Log the failed attempt
            await _eventLogger.LogEventAsync(
                SecurityEventType.AccessControlViolation,
                details: $"Intrusion Detection: Failed hack attempt #{attemptCount}",
                relatedVulnerability: VulnerabilityType.A09_SecurityLoggingFailures,
                severity: "Medium");
        }
        else
        {
            // VULNERABLE: LOGGING FAILURE
            // We do nothing, leaving no trail for the admins.
        }

        return "Access Denied. Try again.";
    }

    public async Task<string> AttemptSensitiveActionAsync(string actionName, bool isAuthorized)
    {
        var isSecure = _securityModeService.IsSecureMode(VulnerabilityType.A09_SecurityLoggingFailures);

        if (!isAuthorized)
        {
            if (isSecure)
            {
                // SECURE: Every failure is logged for audit and monitoring.
                await _eventLogger.LogEventAsync(
                    SecurityEventType.AccessControlViolation,
                    details: $"Unauthorized attempt to perform: {actionName}",
                    relatedVulnerability: VulnerabilityType.A09_SecurityLoggingFailures,
                    severity: "High");
                
                return "Action Denied. (Incident Logged)";
            }
            else
            {
                // VULNERABLE: Silent failure. No record that an attack happened.
                return "Action Denied.";
            }
        }

        return $"Success: {actionName} performed.";
    }
}
