using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using TrustFrame.Core;
using TrustFrame.Infrastructure;
using TrustFrame.Core.Entities;
using TrustFrame.Core.Enums;
using TrustFrame.Core.Interfaces;
using TrustFrame.Infrastructure.Data;
using TrustFrame.Infrastructure.Repositories;
using TrustFrame.Security.Middleware;
using TrustFrame.Security.Services;
using TrustFrame.Security.Vulnerabilities.A01_BrokenAccessControl;
using TrustFrame.Security.Vulnerabilities.A02_CryptographicFailures;
using TrustFrame.Security.Vulnerabilities.A03_Injection;
using TrustFrame.Security.Vulnerabilities.A04_InsecureDesign;
using TrustFrame.Security.Vulnerabilities.A05_SecurityMisconfiguration;
using TrustFrame.Security.Vulnerabilities.A06_VulnerableComponents;
using TrustFrame.Security.Vulnerabilities.A07_AuthenticationFailures;
using TrustFrame.Security.Vulnerabilities.A08_SoftwareDataIntegrity;
using TrustFrame.Security.Vulnerabilities.A09_SecurityLoggingFailures;
using TrustFrame.Security.Vulnerabilities.A10_SSRF;
using TrustFrame.Web.Components;
using TrustFrame.Web.Services;

var builder = WebApplication.CreateBuilder(args);
if (!builder.Environment.IsDevelopment() || !builder.Configuration.GetValue<bool>("EnableLocalLabs"))
    throw new InvalidOperationException("Local lab host disabled. Use TrustFrame.Course or see HOW_TO_RUN.md.");
builder.WebHost.ConfigureKestrel(server => server.ListenLocalhost(7286, endpoint => endpoint.UseHttps()));

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add HttpClient for SSRF Lab
builder.Services.AddHttpClient();

// Add Identity and DbContext
var connectionString = builder.Configuration.GetConnectionString(Constants.DefaultConnectionStringName);

// Register the Factory (Singleton by default)
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

// Register the Context as Scoped (using the Factory) to support Identity and other Scoped services
builder.Services.AddScoped<ApplicationDbContext>(p => 
    p.GetRequiredService<IDbContextFactory<ApplicationDbContext>>().CreateDbContext());

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
    options.Password.RequireDigit = builder.Configuration.GetValue<bool>("IdentitySettings:Password:RequireDigit");
    options.Password.RequireLowercase = builder.Configuration.GetValue<bool>("IdentitySettings:Password:RequireLowercase");
    options.Password.RequireUppercase = builder.Configuration.GetValue<bool>("IdentitySettings:Password:RequireUppercase");
    options.Password.RequireNonAlphanumeric = builder.Configuration.GetValue<bool>("IdentitySettings:Password:RequireNonAlphanumeric");
    options.Password.RequiredLength = builder.Configuration.GetValue<int>("IdentitySettings:Password:RequiredLength");

    options.User.RequireUniqueEmail = builder.Configuration.GetValue<bool>("IdentitySettings:User:RequireUniqueEmail");

    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(builder.Configuration.GetValue<int>("IdentitySettings:Lockout:DefaultLockoutTimeSpanInMinutes"));
    options.Lockout.MaxFailedAccessAttempts = builder.Configuration.GetValue<int>("IdentitySettings:Lockout:MaxFailedAccessAttempts");
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders()
.AddDefaultUI();

builder.Services.ConfigureApplicationCookie(options =>
    {
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.LoginPath = "/Identity/Account/Login";
        options.AccessDeniedPath = "/Identity/Account/AccessDenied";
        options.SlidingExpiration = true;
    });

// Allow anonymous access to specific Identity pages
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AllowAnonymousToPage("/Account/RegisterConfirmation");
    options.Conventions.AllowAnonymousToPage("/Account/ForgotPassword");
    options.Conventions.AllowAnonymousToPage("/Account/ResendEmailConfirmation");
    options.Conventions.AllowAnonymousToPage("/Account/ConfirmEmail");
    options.Conventions.AllowAnonymousToPage("/Account/Lockout");
    options.Conventions.AllowAnonymousToPage("/Account/AccessDenied");
});

// Add Data Protection (for A02)
builder.Services.AddDataProtection();

// Add HttpContextAccessor for security event logging
builder.Services.AddHttpContextAccessor();

// Enforce global authentication
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// Register custom services
builder.Services.AddScoped<ISecurityModeService, SecurityModeService>();
builder.Services.AddScoped<ISecurityEventLogger, SecurityEventLogger>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<LabProgressService>();

// Vulnerability Services
builder.Services.AddScoped<InjectionDemoService>();
builder.Services.AddScoped<AccessControlDemoService>();
builder.Services.AddScoped<CryptoDemoService>();
builder.Services.AddScoped<StoreDemoService>();
builder.Services.AddScoped<MisconfigDemoService>();
builder.Services.AddScoped<ComponentDemoService>();
builder.Services.AddScoped<AuthDemoService>();
builder.Services.AddScoped<IntegrityDemoService>();
builder.Services.AddScoped<LoggingDemoService>();
builder.Services.AddScoped<SsrfDemoService>();

builder.Services.AddSingleton<Tutor>();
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
app.UseMiddleware<SecurityHeadersMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

// Initialize database
await DbInitializer.Initialize(app.Services);

app.MapStaticAssets().AllowAnonymous();
app.MapRazorPages();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapTutor();
app.Run();
