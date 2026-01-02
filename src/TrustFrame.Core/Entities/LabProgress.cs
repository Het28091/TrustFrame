using System.ComponentModel.DataAnnotations;
using TrustFrame.Core.Enums;

namespace TrustFrame.Core.Entities;

public class LabProgress
{
    public int Id { get; set; }
    
    [Required]
    public string UserId { get; set; } = string.Empty;
    
    public VulnerabilityType VulnerabilityType { get; set; }
    
    public bool IsSolved { get; set; }
    
    public DateTime? SolvedAt { get; set; }
    
    public int Attempts { get; set; }
}
