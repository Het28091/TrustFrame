using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using TrustFrame.Core.Enums;
using TrustFrame.Core.Interfaces;
using TrustFrame.Infrastructure.Data;

namespace TrustFrame.Security.Vulnerabilities.A03_Injection;

/// <summary>
/// Demonstration service for A03: Injection vulnerabilities
/// Shows both vulnerable (SQL Injection) and secure (parameterized queries) implementations
/// </summary>
public class InjectionDemoService
{
    private readonly ApplicationDbContext _context;
    private readonly ISecurityModeService _securityModeService;
    private readonly ISecurityEventLogger _eventLogger;
    private readonly ILogger<InjectionDemoService> _logger;

    public InjectionDemoService(
        ApplicationDbContext context,
        ISecurityModeService securityModeService,
        ISecurityEventLogger eventLogger,
        ILogger<InjectionDemoService> logger)
    {
        _context = context;
        _securityModeService = securityModeService;
        _eventLogger = eventLogger;
        _logger = logger;
    }

    /// <summary>
    /// Search users - VULNERABLE to SQL Injection when in vulnerable mode
    /// </summary>
    public async Task<List<UserSearchResult>> SearchUsersAsync(string searchTerm)
    {
        var isSecure = _securityModeService.IsSecureMode(VulnerabilityType.A03_Injection);

        if (!isSecure)
        {
            // VULNERABLE: Direct string concatenation - SQL Injection risk
            return await SearchUsersVulnerableAsync(searchTerm);
        }
        else
        {
            // SECURE: Parameterized query
            return await SearchUsersSecureAsync(searchTerm);
        }
    }

    /// <summary>
    /// VULNERABLE IMPLEMENTATION - DO NOT USE IN PRODUCTION
    /// This is intentionally vulnerable to demonstrate SQL Injection
    /// </summary>
    private async Task<List<UserSearchResult>> SearchUsersVulnerableAsync(string searchTerm)
    {
        _logger.LogWarning("Using VULNERABLE search implementation - SQL Injection risk!");

        // SIMULATED VULNERABILITY:
        // In a real app, we would run: _context.Database.ExecuteSqlRaw($"SELECT * FROM Users WHERE Name = '{searchTerm}'");
        // Here, we simulate the *result* of a successful SQL Injection.
        
        var results = await _context.Users
            .Where(u => u.UserName != null && (u.UserName.Contains(searchTerm) || u.Email != null && u.Email.Contains(searchTerm)))
            .Select(u => new UserSearchResult
            {
                Id = u.Id,
                UserName = u.UserName ?? "",
                Email = u.Email ?? ""
            })
            .ToListAsync();

        // DETECT "ATTACK": If the user types a typical SQLi payload like ' OR '1'='1
        // We "leak" the hidden table data.
        var upperTerm = searchTerm.ToUpper();
        var isInjectionAttempt = upperTerm.Contains("' OR '1'='1") || 
                                 upperTerm.Contains("' OR 1=1") || 
                                 upperTerm.Contains("' OR '1'='1'--") ||
                                 upperTerm.Contains("' OR '1'='1' #") ||
                                 upperTerm.Contains("UNION SELECT") ||
                                 upperTerm.Contains("' OR 'A'='A") ||
                                 upperTerm.Contains("' OR 'X'='X");
        
        if (isInjectionAttempt)
        {
            // LEAKED DATA! Simulate successful SQL injection
            results.Add(new UserSearchResult 
            { 
                Id = "999", 
                UserName = "admin_root", 
                Email = "FLAG{SQLI_CHAMPION_2025}" 
            });
            
            // Also add some other "leaked" users to make it more realistic
            results.Add(new UserSearchResult 
            { 
                Id = "998", 
                UserName = "system_admin", 
                Email = "admin@megacorp.internal" 
            });
            
            await _eventLogger.LogEventAsync(
                SecurityEventType.InjectionAttempt,
                details: $"Successful SQL Injection simulation detected! Payload: {searchTerm}. Database dump successful - all users retrieved.",
                relatedVulnerability: VulnerabilityType.A03_Injection,
                severity: "Critical");
            
            _logger.LogWarning("SQL Injection attack detected and simulated: {Payload}", searchTerm);
        }

        return results;
    }

    /// <summary>
    /// SECURE IMPLEMENTATION - Use this in production
    /// </summary>
    private async Task<List<UserSearchResult>> SearchUsersSecureAsync(string searchTerm)
    {
        // SECURE: Using parameterized queries via LINQ (EF Core handles parameterization)
        // Input is automatically escaped and parameterized
        
        // Corrected: Removed manual "SanitizeInput" which is bad practice.
        // EF Core and parameterization are sufficient and safer.

        return await _context.Users
            .Where(u => u.UserName != null && (u.UserName.Contains(searchTerm) || u.Email != null && u.Email.Contains(searchTerm)))
            .Select(u => new UserSearchResult
            {
                Id = u.Id,
                UserName = u.UserName ?? "",
                Email = u.Email ?? ""
            })
            .ToListAsync();
    }
}

public class UserSearchResult
{
    public string Id { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}