using System.Security.Claims;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TrustFrame.Core.Entities;
using TrustFrame.Core.Enums;
using TrustFrame.Core.Interfaces;
using TrustFrame.Infrastructure.Data;

namespace TrustFrame.Security.Vulnerabilities.A02_CryptographicFailures;

public class CryptoDemoService
{
    private readonly ApplicationDbContext _context;
    private readonly ISecurityModeService _securityModeService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDataProtector _protector;

    public CryptoDemoService(
        ApplicationDbContext context,
        ISecurityModeService securityModeService,
        IHttpContextAccessor httpContextAccessor,
        IDataProtectionProvider dataProtectionProvider)
    {
        _context = context;
        _securityModeService = securityModeService;
        _httpContextAccessor = httpContextAccessor;
        _protector = dataProtectionProvider.CreateProtector("TrustFrame.SensitiveData");
    }

    public async Task SeedVulnerableDataAsync()
    {
        var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return;

        if (!await _context.SensitiveData.AnyAsync(d => d.DataName == "MasterKey"))
        {
            // Seed the flag encoded in Base64 (weak/reversible)
            var flag = "FLAG{WEAK_CRYPTO_HASH}";
            var weakValue = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(flag));
            
            var data = new SensitiveData
            {
                OwnerId = userId,
                DataName = "MasterKey",
                VulnerableValue = weakValue, // Stored as Base64 (simulating weak/reversible encryption)
                CreatedAt = DateTime.UtcNow
            };
            
            _context.SensitiveData.Add(data);
            await _context.SaveChangesAsync();
        }
    }

    public async Task SaveSensitiveDataAsync(string name, string value)
    {
        var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return;

        var isSecure = _securityModeService.IsSecureMode(VulnerabilityType.A02_CryptographicFailures);

        var data = new SensitiveData
        {
            OwnerId = userId,
            DataName = name,
            CreatedAt = DateTime.UtcNow
        };

        if (isSecure)
        {
            // SECURE: Encrypt the data before storage
            data.EncryptedValue = _protector.Protect(value);
            data.VulnerableValue = null; // Do not store plain text
        }
        else
        {
            // VULNERABLE: Store plain text
            data.VulnerableValue = value;
            data.EncryptedValue = null;
        }

        _context.SensitiveData.Add(data);
        await _context.SaveChangesAsync();
    }

    public async Task<List<SensitiveDataDisplay>> GetMyDataAsync()
    {
        var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return new List<SensitiveDataDisplay>();

        var entities = await _context.SensitiveData
            .Where(d => d.OwnerId == userId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();

        var result = new List<SensitiveDataDisplay>();

        foreach (var entity in entities)
        {
            var display = new SensitiveDataDisplay
            {
                Id = entity.Id,
                Name = entity.DataName,
                CreatedAt = entity.CreatedAt,
                // In a real scenario, we might decrypt automatically, but for the demo 
                // we want to show what is ACTUALLY in the DB vs what is retrieved.
                StoredValue = entity.VulnerableValue ?? entity.EncryptedValue ?? "[Empty]"
            };

            // Attempt to decrypt if encrypted
            if (!string.IsNullOrEmpty(entity.EncryptedValue))
            {
                try
                {
                    display.DecryptedValue = _protector.Unprotect(entity.EncryptedValue);
                    display.IsEncrypted = true;
                }
                catch
                {
                    display.DecryptedValue = "[Decryption Failed]";
                }
            }
            else
            {
                display.DecryptedValue = entity.VulnerableValue ?? "";
                display.IsEncrypted = false;
            }

            result.Add(display);
        }

        return result;
    }
}

public class SensitiveDataDisplay
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string StoredValue { get; set; } = string.Empty; // What is physically in DB
    public string DecryptedValue { get; set; } = string.Empty; // The usable value
    public bool IsEncrypted { get; set; }
    public DateTime CreatedAt { get; set; }
}
