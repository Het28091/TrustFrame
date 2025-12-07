using TrustFrame.Core.Enums;

namespace TrustFrame.Core.Interfaces;

/// <summary>
/// Service for managing security modes (vulnerable vs secure)
/// </summary>
public interface ISecurityModeService
{
    /// <summary>
    /// Get the current security mode for a specific vulnerability
    /// </summary>
    SecurityMode GetMode(VulnerabilityType vulnerability);

    /// <summary>
    /// Set the security mode for a specific vulnerability
    /// </summary>
    Task SetModeAsync(VulnerabilityType vulnerability, SecurityMode mode);

    /// <summary>
    /// Check if secure mode is enabled for a vulnerability
    /// </summary>
    bool IsSecureMode(VulnerabilityType vulnerability);

    /// <summary>
    /// Get all security settings
    /// </summary>
    Task<Dictionary<VulnerabilityType, SecurityMode>> GetAllModesAsync();
}