using TrustFrame.Core.Entities;
using TrustFrame.Core.Enums;

namespace TrustFrame.Core.Interfaces;

/// <summary>
/// Service for logging security events
/// </summary>
public interface ISecurityEventLogger
{
    Task LogEventAsync(SecurityEventType eventType, string? userId = null, string? details = null,
        VulnerabilityType? relatedVulnerability = null, string? severity = "Medium");

    Task LogEventAsync(SecurityEvent securityEvent);

    Task<IEnumerable<SecurityEvent>> GetRecentEventsAsync(int count = 100);

    Task<IEnumerable<SecurityEvent>> GetEventsByTypeAsync(SecurityEventType eventType, int count = 100);

        Task<IEnumerable<SecurityEvent>> GetEventsByVulnerabilityAsync(

            VulnerabilityType vulnerability,

            int count = 100);

    

        Task<Dictionary<string, int>> GetEventStatisticsAsync();

        

        Task<IEnumerable<SecurityEvent>> GetEventsBySeverityAsync(string severity, int count = 100);

    }