using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using TrustFrame.Core.Entities;
using TrustFrame.Core.Enums;
using TrustFrame.Core.Interfaces;
using TrustFrame.Infrastructure;
using TrustFrame.Infrastructure.Data;
using TrustFrame.Infrastructure.Repositories;
using TrustFrame.Security.Services;
using TrustFrame.Security.Vulnerabilities.A03_Injection;
using TrustFrame.Web.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add Database Context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Identity (simplified for now - can be expanded later)
builder.Services.AddIdentityCore<IdentityUser>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;

    // User settings
    options.User.RequireUniqueEmail = true;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

// Add HttpContextAccessor for security event logging
builder.Services.AddHttpContextAccessor();

// Register custom services
builder.Services.AddScoped<ISecurityModeService, SecurityModeService>();
builder.Services.AddScoped<ISecurityEventLogger, SecurityEventLogger>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<InjectionDemoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var logger = services.GetRequiredService<ILogger<Program>>();

        // Apply database migrations
        context.Database.Migrate();
        logger.LogInformation("Database migrations applied successfully.");

        // Ensure security settings are seeded (if not already present)
        if (!context.SecuritySettings.Any())
        {
            var vulnerabilityTypes = Enum.GetValues<TrustFrame.Core.Enums.VulnerabilityType>();
            var settings = new List<TrustFrame.Core.Entities.SecuritySetting>();

            foreach (var vulnType in vulnerabilityTypes)
            {
                settings.Add(new TrustFrame.Core.Entities.SecuritySetting
                {
                    Id = Guid.NewGuid(),
                    VulnerabilityType = vulnType,
                    SecurityMode = TrustFrame.Core.Enums.SecurityMode.Secure,
                    IsEnabled = true,
                    Description = $"Security setting for {vulnType}",
                    CreatedAt = DateTime.UtcNow
                });
            }

            context.SecuritySettings.AddRange(settings);
            context.SaveChanges();
            logger.LogInformation("Security settings seeded successfully.");
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred initializing the database.");
    }
}

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();