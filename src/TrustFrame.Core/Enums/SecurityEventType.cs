namespace TrustFrame.Core.Enums;

/// <summary>
/// Types of security events for logging and monitoring
/// </summary>
public enum SecurityEventType
{
    AuthenticationSuccess,
    AuthenticationFailure,
    AuthorizationFailure,
    InjectionAttempt,
    AccessControlViolation,
    CryptographicFailure,
    SecurityConfigurationChange,
    VulnerabilityExploitAttempt,
    SuspiciousActivity,
    DataExposure,
    SessionHijackAttempt,
    RateLimitExceeded,
    Other
}