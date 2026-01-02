using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TrustFrame.Core.Entities;
using TrustFrame.Core.Enums;
using TrustFrame.Core.Interfaces;
using TrustFrame.Infrastructure.Data;

namespace TrustFrame.Security.Vulnerabilities.A04_InsecureDesign;

public class StoreDemoService
{
    private readonly ApplicationDbContext _context;
    private readonly ISecurityModeService _securityModeService;
    private readonly ISecurityEventLogger _eventLogger;
    private readonly ILogger<StoreDemoService> _logger;

    public StoreDemoService(
        ApplicationDbContext context,
        ISecurityModeService securityModeService,
        ISecurityEventLogger eventLogger,
        ILogger<StoreDemoService> logger)
    {
        _context = context;
        _securityModeService = securityModeService;
        _eventLogger = eventLogger;
        _logger = logger;
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        if (!await _context.Products.AnyAsync())
        {
            // Seed data if empty
            await _context.Products.AddRangeAsync(
                new Product { Id = Guid.NewGuid(), Name = "Gaming Laptop", BasePrice = 1500.00m, Description = "High performance machine" },
                new Product { Id = Guid.NewGuid(), Name = "Mechanical Keyboard", BasePrice = 100.00m, Description = "Clicky keys" },
                new Product { Id = Guid.Parse("77777777-7777-7777-7777-777777777777"), Name = "Golden Flag Ticket", BasePrice = 1000000.00m, Description = "Redeem for CTF Flag. Only for billionaires." }
            );
            await _context.SaveChangesAsync();
        }
        
        return await _context.Products.ToListAsync();
    }

    /// <summary>
    /// Process a purchase order.
    /// Vulnerability: Trusts the price sent by the client.
    /// </summary>
    public async Task<OrderResult> PurchaseAsync(Guid productId, int quantity, decimal clientProvidedPrice)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null) return new OrderResult { Success = false, Message = "Product not found" };

        var isSecure = _securityModeService.IsSecureMode(VulnerabilityType.A04_InsecureDesign);
        decimal finalPrice;

        if (!isSecure)
        {
            // VULNERABLE: Insecure Design (Mass Assignment / Trusting Client)
            // We accept the price the client sent us without validation.
            // A malicious user can intercept the request and change price to 0.01
            finalPrice = clientProvidedPrice;
        }
        else
        {
            // SECURE: We ignore the client's price and use the source of truth (Database)
            finalPrice = product.BasePrice;
        }

        var total = finalPrice * quantity;
        
        // CHECK FOR FLAG CONDITION
        // If they bought the Golden Ticket (Price 1M)
        if (product.Name == "Golden Flag Ticket")
        {
             // If they managed to buy it for less than the base price (Exploit Success)
             // OR if they are actually a billionaire (unlikely in demo)
             if (finalPrice < product.BasePrice)
             {
                 return new OrderResult 
                 { 
                    Success = true, 
                    Message = $"Payment Successful! You exploited the design flaw to buy the ticket for {finalPrice:C}! Here is your reward: FLAG{{DESIGN_FLAW_BILLIONAIRE}}",
                    ChargedAmount = total
                 };
             }
        }
        
        return new OrderResult 
        { 
            Success = true, 
            Message = $"Purchased {quantity} x {product.Name} @ {finalPrice:C} each. Total: {total:C}",
            ChargedAmount = total
        };
    }
}

public class OrderResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public decimal ChargedAmount { get; set; }
}
