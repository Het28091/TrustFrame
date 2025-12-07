using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

using TrustFrame.Core;
using TrustFrame.Infrastructure;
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
    options.UseSqlite(builder.Configuration.GetConnectionString(Constants.DefaultConnectionStringName)));

// Add Identity
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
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

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.LoginPath = "/Identity/Account/Login";
        options.AccessDeniedPath = "/Identity/Account/AccessDenied";
        options.SlidingExpiration = true;
    });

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
DbInitializer.Initialize(app.Services);

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();