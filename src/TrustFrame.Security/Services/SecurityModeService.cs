using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using TrustFrame.Core.Enums;
using TrustFrame.Core.Interfaces;
using TrustFrame.Infrastructure.Data;
using TrustFrame.Infrastructure.Repositories;

namespace TrustFrame.Security.Services;

public class SecurityModeService : ISecurityModeService
{
    private readonly Repository<Core.Entities.SecuritySetting> _repository;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<SecurityModeService> _logger;
    private Dictionary<VulnerabilityType, SecurityMode>? _cache;

    public SecurityModeService(
        ApplicationDbContext context,
        ILogger<SecurityModeService> logger)
    {
        _context = context;
        _logger = logger;
        _repository = new Repository<Core.Entities.SecuritySetting>(context);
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
            // Load from database (synchronous access - EF Core handles this)
            var setting = _context.SecuritySettings
                .AsNoTracking()
                .FirstOrDefault(s => s.VulnerabilityType == vulnerability);

            if (setting == null)
            {
                _logger.LogWarning("Security setting not found for {Vulnerability}, defaulting to Secure", vulnerability);
                return SecurityMode.Secure; // Default to secure
            }

            // Update cache
            _cache ??= new Dictionary<VulnerabilityType, SecurityMode>();
            _cache[vulnerability] = setting.SecurityMode;

            return setting.SecurityMode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting security mode for {Vulnerability}, defaulting to Secure", vulnerability);
            return SecurityMode.Secure; // Default to secure on error
        }
    }

    public async Task SetModeAsync(VulnerabilityType vulnerability, SecurityMode mode)
    {
        var setting = await _context.SecuritySettings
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
            await _repository.AddAsync(setting);
        }
        else
        {
            setting.SecurityMode = mode;
            setting.UpdatedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(setting);
        }

        await _context.SaveChangesAsync();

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
        var settings = await _context.SecuritySettings.ToListAsync();
        return settings.ToDictionary(s => s.VulnerabilityType, s => s.SecurityMode);
    }
}