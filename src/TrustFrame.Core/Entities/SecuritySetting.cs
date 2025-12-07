using TrustFrame.Core.Enums;

namespace TrustFrame.Core.Entities;

/// <summary>
/// Security configuration settings for vulnerability modes
/// </summary>
public class SecuritySetting : BaseEntity
{
    public VulnerabilityType VulnerabilityType { get; set; }
    public SecurityMode SecurityMode { get; set; }
    public string? ConfigurationJson { get; set; }
    public bool IsEnabled { get; set; } = true;
    public string? Description { get; set; }
}