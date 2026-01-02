using System;
using TrustFrame.Core.Entities;

namespace TrustFrame.Core.Entities;

public class SensitiveData : BaseEntity
{
    public string OwnerId { get; set; } = string.Empty;
    public string DataName { get; set; } = string.Empty;
    
    // Secure Mode stores here (Encrypted)
    public string? EncryptedValue { get; set; }

    // Vulnerable Mode stores here (Plain Text)
    public string? VulnerableValue { get; set; } 
}
