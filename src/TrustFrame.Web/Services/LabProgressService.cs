using Microsoft.EntityFrameworkCore;
using TrustFrame.Core.Entities;
using TrustFrame.Core.Enums;
using TrustFrame.Infrastructure.Data;

namespace TrustFrame.Web.Services;

public class LabProgressService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public LabProgressService(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<LabProgress?> GetProgressAsync(string userId, VulnerabilityType type)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.LabProgress
            .FirstOrDefaultAsync(p => p.UserId == userId && p.VulnerabilityType == type);
    }

    public async Task<List<LabProgress>> GetAllProgressAsync(string userId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.LabProgress
            .Where(p => p.UserId == userId)
            .ToListAsync();
    }

    public async Task<bool> SubmitFlagAsync(string userId, VulnerabilityType type, string submittedFlag, string actualFlag)
    {
        if (string.IsNullOrEmpty(userId)) throw new ArgumentException("User ID cannot be empty.");

        using var context = await _contextFactory.CreateDbContextAsync();
        
        var progress = await context.LabProgress
            .FirstOrDefaultAsync(p => p.UserId == userId && p.VulnerabilityType == type);

        if (progress == null)
        {
            progress = new LabProgress
            {
                UserId = userId,
                VulnerabilityType = type,
                Attempts = 0,
                IsSolved = false
            };
            context.LabProgress.Add(progress);
        }

        if (progress.IsSolved) return true; // Already solved

        progress.Attempts++;

        if (string.Equals(submittedFlag.Trim(), actualFlag, StringComparison.OrdinalIgnoreCase))
        {
            progress.IsSolved = true;
            progress.SolvedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
            return true;
        }

        await context.SaveChangesAsync();
        return false;
    }
}
