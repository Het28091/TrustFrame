namespace TrustFrame.Core.Enums;

/// <summary>
/// Security mode for vulnerability demonstrations
/// </summary>
public enum SecurityMode
{
    /// <summary>
    /// Intentionally vulnerable implementation for demonstration
    /// </summary>
    Vulnerable,

    /// <summary>
    /// Production-ready secure implementation
    /// </summary>
    Secure,

    /// <summary>
    /// Mix of both for side-by-side comparison
    /// </summary>
    Hybrid
}