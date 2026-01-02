using System;
using TrustFrame.Core.Entities;

namespace TrustFrame.Core.Entities;

public class Document : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string OwnerId { get; set; } = string.Empty; // Links to IdentityUser
    public bool IsConfidential { get; set; } = false;
}
