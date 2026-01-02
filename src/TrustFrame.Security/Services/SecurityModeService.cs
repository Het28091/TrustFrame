using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using TrustFrame.Core.Enums;
using TrustFrame.Core.Interfaces;
using TrustFrame.Infrastructure.Data;
using TrustFrame.Infrastructure.Repositories;

namespace TrustFrame.Security.Services;

public class SecurityModeService : ISecurityModeService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
    private readonly ILogger<SecurityModeService> _logger;
    private Dictionary<VulnerabilityType, SecurityMode>? _cache;

    public SecurityModeService(
        IDbContextFactory<ApplicationDbContext> contextFactory,
        ILogger<SecurityModeService> logger)
    {
        _contextFactory = contextFactory;
        _logger = logger;
    }

    public SecurityMode GetMode(VulnerabilityType vulnerability)
    {
        // Try cache first
        if (_cache != null && _cache.TryGetValue(vulnerability, out var cachedMode))
        {
            return cachedMode;
        }

        try
        {
            // Use a short-lived context for reading
            using var context = _contextFactory.CreateDbContext();
            
            var setting = context.SecuritySettings
                .AsNoTracking()
                .FirstOrDefault(s => s.VulnerabilityType == vulnerability);

            if (setting == null)
            {
                return SecurityMode.Secure; // Default to secure
            }

            // Update cache
            _cache ??= new Dictionary<VulnerabilityType, SecurityMode>();
            _cache[vulnerability] = setting.SecurityMode;

            return setting.SecurityMode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting security mode for {Vulnerability}", vulnerability);
            return SecurityMode.Secure;
        }
    }

    public async Task SetModeAsync(VulnerabilityType vulnerability, SecurityMode mode)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        var repository = new Repository<Core.Entities.SecuritySetting>(context);

        var setting = await context.SecuritySettings
            .FirstOrDefaultAsync(s => s.VulnerabilityType == vulnerability);

        if (setting == null)
        {
            setting = new Core.Entities.SecuritySetting
            {
                Id = Guid.NewGuid(),
                VulnerabilityType = vulnerability,
                SecurityMode = mode,
                IsEnabled = true,
                CreatedAt = DateTime.UtcNow
            };
            await repository.AddAsync(setting);
        }
        else
        {
            setting.SecurityMode = mode;
            setting.UpdatedAt = DateTime.UtcNow;
            await repository.UpdateAsync(setting);
        }

        await context.SaveChangesAsync();

        // Update cache
        _cache ??= new Dictionary<VulnerabilityType, SecurityMode>();
        _cache[vulnerability] = mode;

        _logger.LogInformation("Security mode changed for {Vulnerability} to {Mode}", vulnerability, mode);
    }

    public bool IsSecureMode(VulnerabilityType vulnerability)
    {
        var mode = GetMode(vulnerability);
        return mode == SecurityMode.Secure || mode == SecurityMode.Hybrid;
    }

    public async Task<Dictionary<VulnerabilityType, SecurityMode>> GetAllModesAsync()
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        var settings = await context.SecuritySettings.ToListAsync();
        return settings.ToDictionary(s => s.VulnerabilityType, s => s.SecurityMode);
    }
}