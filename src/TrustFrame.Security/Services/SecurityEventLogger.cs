using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using TrustFrame.Core.Entities;
using TrustFrame.Core.Enums;
using TrustFrame.Core.Interfaces;
using TrustFrame.Infrastructure.Data;

namespace TrustFrame.Security.Services;

public class SecurityEventLogger : ISecurityEventLogger
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<SecurityEventLogger> _logger;

    public SecurityEventLogger(
        ApplicationDbContext context,
        IHttpContextAccessor httpContextAccessor,
        ILogger<SecurityEventLogger> logger)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task LogEventAsync(
        SecurityEventType eventType,
        string? userId = null,
        string? details = null,
        VulnerabilityType? relatedVulnerability = null,
        string? severity = "Medium")
    {
        var httpContext = _httpContextAccessor.HttpContext;
        var securityEvent = new SecurityEvent
        {
            Id = Guid.NewGuid(),
            EventType = eventType,
            UserId = userId ?? httpContext?.User?.Identity?.Name,
            UserName = httpContext?.User?.Identity?.Name,
            IpAddress = httpContext?.Connection?.RemoteIpAddress?.ToString(),
            UserAgent = httpContext?.Request?.Headers["User-Agent"].ToString(),
            RequestPath = httpContext?.Request?.Path.Value,
            RequestMethod = httpContext?.Request?.Method,
            Details = details,
            Severity = severity,
            RelatedVulnerability = relatedVulnerability,
            IsResolved = false,
            CreatedAt = DateTime.UtcNow
        };

        await LogEventAsync(securityEvent);
    }

    public async Task LogEventAsync(SecurityEvent securityEvent)
    {
        try
        {
            await _context.SecurityEvents.AddAsync(securityEvent);
            await _context.SaveChangesAsync();

            // Also log to application logger
            _logger.LogWarning(
                "Security Event: {EventType} | User: {UserId} | Severity: {Severity} | Details: {Details}",
                securityEvent.EventType,
                securityEvent.UserId,
                securityEvent.Severity,
                securityEvent.Details);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to log security event");
            // Don't throw - logging failures shouldn't break the application
        }
    }

    public async Task<IEnumerable<SecurityEvent>> GetRecentEventsAsync(int count = 100)
    {
        return await _context.SecurityEvents
            .OrderByDescending(e => e.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IEnumerable<SecurityEvent>> GetEventsByTypeAsync(SecurityEventType eventType, int count = 100)
    {
        return await _context.SecurityEvents
            .Where(e => e.EventType == eventType)
            .OrderByDescending(e => e.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IEnumerable<SecurityEvent>> GetEventsByVulnerabilityAsync(
        VulnerabilityType vulnerability,
        int count = 100)
    {
        return await _context.SecurityEvents
            .Where(e => e.RelatedVulnerability == vulnerability)
            .OrderByDescending(e => e.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<Dictionary<string, int>> GetEventStatisticsAsync()
    {
        return await _context.SecurityEvents
            .GroupBy(e => e.EventType.ToString())
            .Select(g => new { Key = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);
    }

    public async Task<IEnumerable<SecurityEvent>> GetEventsBySeverityAsync(string severity, int count = 100)
    {
        return await _context.SecurityEvents
            .Where(e => e.Severity == severity)
            .OrderByDescending(e => e.CreatedAt)
            .Take(count)
            .ToListAsync();
    }
}