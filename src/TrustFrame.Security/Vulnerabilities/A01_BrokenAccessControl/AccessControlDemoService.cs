using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TrustFrame.Core.Entities;
using TrustFrame.Core.Enums;
using TrustFrame.Core.Interfaces;
using TrustFrame.Infrastructure.Data;

namespace TrustFrame.Security.Vulnerabilities.A01_BrokenAccessControl;

public class AccessControlDemoService
{
    private readonly ApplicationDbContext _context;
    private readonly ISecurityModeService _securityModeService;
    private readonly ISecurityEventLogger _eventLogger;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<AccessControlDemoService> _logger;

    public AccessControlDemoService(
        ApplicationDbContext context,
        ISecurityModeService securityModeService,
        ISecurityEventLogger eventLogger,
        IHttpContextAccessor httpContextAccessor,
        ILogger<AccessControlDemoService> logger)
    {
        _context = context;
        _securityModeService = securityModeService;
        _eventLogger = eventLogger;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task<Document?> GetDocumentAsync(Guid documentId)
    {
        var isSecure = _securityModeService.IsSecureMode(VulnerabilityType.A01_BrokenAccessControl);

        if (!isSecure)
        {
            return await GetDocumentVulnerableAsync(documentId);
        }
        else
        {
            return await GetDocumentSecureAsync(documentId);
        }
    }

    private async Task<Document?> GetDocumentVulnerableAsync(Guid documentId)
    {
        // VULNERABLE: Insecure Direct Object Reference (IDOR)
        // We simply look up the document by ID without checking if the current user owns it.
        var document = await _context.Documents.FindAsync(documentId);

        if (document != null)
        {
            var currentUserId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // Log if this was actually an unauthorized access (for demo purposes)
            if (document.OwnerId != currentUserId)
            {
                 await _eventLogger.LogEventAsync(
                    SecurityEventType.AccessControlViolation,
                    details: $"IDOR Exploit: User {currentUserId} accessed Document {documentId} belonging to {document.OwnerId}",
                    relatedVulnerability: VulnerabilityType.A01_BrokenAccessControl,
                    severity: "High");
            }
        }

        return document;
    }

    private async Task<Document?> GetDocumentSecureAsync(Guid documentId)
    {
        var currentUserId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(currentUserId))
        {
            _logger.LogWarning("Anonymous user attempted to access document {DocumentId}", documentId);
            await _eventLogger.LogEventAsync(
                SecurityEventType.AccessControlViolation,
                details: $"Anonymous access attempt to document {documentId}",
                relatedVulnerability: VulnerabilityType.A01_BrokenAccessControl,
                severity: "Medium");
            return null;
        }

        // SECURE: We ensure the document exists AND the OwnerId matches the current user.
        var document = await _context.Documents
            .FirstOrDefaultAsync(d => d.Id == documentId && d.OwnerId == currentUserId);

        if (document == null)
        {
             // Check if it exists but belongs to someone else (for logging)
             var exists = await _context.Documents.AnyAsync(d => d.Id == documentId);
             if (exists)
             {
                 _logger.LogWarning("User {UserId} attempted to access unauthorized document {DocumentId}", currentUserId, documentId);
                 await _eventLogger.LogEventAsync(
                     SecurityEventType.AccessControlViolation,
                     details: $"IDOR attempt blocked: User {currentUserId} tried to access document {documentId} owned by another user",
                     relatedVulnerability: VulnerabilityType.A01_BrokenAccessControl,
                     severity: "High");
             }
        }

        return document;
    }

    public async Task SeedDemoDocumentsAsync(string userId1, string userId2)
    {
        if (await _context.Documents.AnyAsync()) return;

        var docs = new List<Document>
        {
            new Document 
            { 
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), 
                Title = "User 1 Secret Diary", 
                Content = "I really like pizza.", 
                OwnerId = userId1, 
                IsConfidential = true,
                CreatedAt = DateTime.UtcNow
            },
             new Document 
            { 
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), 
                Title = "User 1 Public Notes", 
                Content = "Meeting at 5 PM.", 
                OwnerId = userId1, 
                IsConfidential = false,
                CreatedAt = DateTime.UtcNow
            },
            new Document 
            { 
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), 
                Title = "User 2 Performance Review", 
                Content = "Exceeds expectations.", 
                OwnerId = userId2, 
                IsConfidential = true,
                CreatedAt = DateTime.UtcNow
            },
            // The Flag Document
            new Document
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999999"),
                Title = "CEO's Secret Ledger (Confidential)",
                Content = "Embezzlement Plan:\n1. Buy all pizza.\n2. ...\n3. Profit.\n\nHere is the secret code: FLAG{IDOR_MASTER_2025}",
                OwnerId = userId2, // Owned by "CEO" (User 2)
                IsConfidential = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        await _context.Documents.AddRangeAsync(docs);
        await _context.SaveChangesAsync();
    }
    
    public async Task<List<Document>> GetAllDocumentsForDemoAsync()
    {
         // Helper for the UI to show available IDs to "Hack"
         return await _context.Documents.ToListAsync();
    }
}
