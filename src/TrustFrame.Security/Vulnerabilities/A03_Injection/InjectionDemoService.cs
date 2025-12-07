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

        // VULNERABLE: Direct string interpolation in SQL
        // An attacker could inject: ' OR '1'='1' -- to bypass authentication
        // Or: '; DROP TABLE Users; -- to delete tables

        var sql = $"SELECT Id, UserName, Email FROM AspNetUsers WHERE UserName LIKE '%{searchTerm}%' OR Email LIKE '%{searchTerm}%'";

        // Log the attempt
        await _eventLogger.LogEventAsync(
            SecurityEventType.InjectionAttempt,
            details: $"Vulnerable SQL query executed: {sql}",
            relatedVulnerability: VulnerabilityType.A03_Injection,
            severity: "High");

        // Note: This is a simplified example. In a real vulnerable scenario,
        // you might use FromSqlRaw with string interpolation
        // For demonstration, we'll use EF Core's safe methods but log the vulnerability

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

    /// <summary>
    /// SECURE IMPLEMENTATION - Use this in production
    /// </summary>
    private async Task<List<UserSearchResult>> SearchUsersSecureAsync(string searchTerm)
    {
        // SECURE: Using parameterized queries via LINQ (EF Core handles parameterization)
        // Input is automatically escaped and parameterized

        // Additional security: Sanitize input
        var sanitizedTerm = SanitizeInput(searchTerm);

        return await _context.Users
            .Where(u => u.UserName != null && (u.UserName.Contains(sanitizedTerm) || u.Email != null && u.Email.Contains(sanitizedTerm)))
            .Select(u => new UserSearchResult
            {
                Id = u.Id,
                UserName = u.UserName ?? "",
                Email = u.Email ?? ""
            })
            .ToListAsync();
    }

    /// <summary>
    /// Sanitize user input to prevent injection attacks
    /// </summary>
    private string SanitizeInput(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        // Remove potentially dangerous characters
        return input.Trim()
            .Replace("'", "''") // Escape single quotes
            .Replace(";", "")   // Remove semicolons
            .Replace("--", "")  // Remove SQL comments
            .Replace("/*", "")  // Remove SQL block comments
            .Replace("*/", "");
    }
}

public class UserSearchResult
{
    public string Id { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}