using TrustFrame.Core.Enums;

namespace TrustFrame.Core.Entities;

/// <summary>
/// Security event for audit logging and monitoring
/// </summary>
public class SecurityEvent : BaseEntity
{
    public SecurityEventType EventType { get; set; }
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? RequestPath { get; set; }
    public string? RequestMethod { get; set; }
    public string? Details { get; set; }
    public string? Severity { get; set; } // Low, Medium, High, Critical
    public VulnerabilityType? RelatedVulnerability { get; set; }
    public bool IsResolved { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public string? ResolvedBy { get; set; }
}