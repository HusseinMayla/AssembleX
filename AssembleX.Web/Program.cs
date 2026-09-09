using AssembleX.Core.Interfaces;
using AssembleX.Infrastructure.Data;
using AssembleX.Infrastructure.Repositories;
using AssembleX.Infrastructure.UnitOfWork;
using AssembleX.Services.BackgroundJobs;
using AssembleX.Services.Interfaces;
using AssembleX.Services.Managers;
using AssembleX.Services.Mapping;
using AssembleX.Services.Scraper;
using AssembleX.Web.Middlewares;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Events;

// 1. Configure Serilog Bootstrap Logger
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/app_log_.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("Starting AssembleX Web Application...");

    var builder = WebApplication.CreateBuilder(args);

    // Use Serilog
    builder.Host.UseSerilog();

    // 2. Database Connection
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Server=(localdb)\\mssqllocaldb;Database=AssembleXDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString));

    // 3. Identity Setup with Relaxed Password Policies
    builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        // Simple authentication rules for frictionless testing & grading
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequiredLength = 6;
        options.Password.RequiredUniqueChars = 0;
        options.SignIn.RequireConfirmedAccount = false;
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromDays(36500);
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

    // Revalidate security stamp immediately on every request
    builder.Services.Configure<SecurityStampValidatorOptions>(options =>
    {
        options.ValidationInterval = TimeSpan.Zero;
    });

    // 4. Configure Application Cookie Authentication Paths
    builder.Services.ConfigureApplicationCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ReturnUrlParameter = "ReturnUrl";
        options.SlidingExpiration = true;
    });

    // 5. Authorization Policies & Fallback Default-Deny Policy (COMP420 Chapter 11)
    builder.Services.AddAuthorization(options =>
    {
        // Fallback policy requires authenticated user unless endpoint has [AllowAnonymous]
        options.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();

        options.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Admin"));
        options.AddPolicy("RequireStaffRole", policy => policy.RequireRole("Admin", "Staff"));
        options.AddPolicy("RequireCustomerRole", policy => policy.RequireRole("Customer", "Admin", "Staff"));
    });

    // 6. Dependency Injection: Data Access Layer
    builder.Services.AddScoped(typeof(IRepository<,>), typeof(Repository<,>));
    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
    builder.Services.AddScoped<DataSeeder>();

    // 7. Dependency Injection: Business Service Managers (Strict Middleman)
    builder.Services.AddScoped<IComponentManager, ComponentManager>();
    builder.Services.AddScoped<IPcBuildManager, PcBuildManager>();
    builder.Services.AddScoped<ICategoryManager, CategoryManager>();
    builder.Services.AddScoped<IManufacturerManager, ManufacturerManager>();
    builder.Services.AddScoped<IReviewManager, ReviewManager>();
    builder.Services.AddScoped<IRetailerListingManager, RetailerListingManager>();
    builder.Services.AddScoped<IReportManager, ReportManager>();
    builder.Services.AddScoped<IHardwareScraperService, HardwareScraperService>();
    builder.Services.AddHttpClient<IAiBuildAssistantService, AiBuildAssistantService>();

    // 8. AutoMapper Registration
    builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

    // 9. Background Hosted Service (COMP420 Chapter 10)
    builder.Services.AddHostedService<BuildStatsBackgroundService>();

    // 10. MVC Controllers with Views
    builder.Services.AddControllersWithViews();

    // 10. Swagger / OpenAPI Documentation
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "AssembleX REST API",
            Version = "v1",
            Description = "AssembleX PC Component Marketplace and Rig Builder Public API"
        });
    });

    var app = builder.Build();

    // 11. Database Migration & Automatic Data Seeding on Startup
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            var seeder = services.GetRequiredService<DataSeeder>();
            if (args.Contains("--reset-db"))
            {
                Log.Information("Resetting and reseeding AssembleX database...");
                await seeder.ResetAndSeedAsync();
                Log.Information("AssembleX Database dropped, recreated, and master catalog seeded successfully.");
            }
            else
            {
                await seeder.SeedAsync();
                Log.Information("AssembleX Database schema and master catalog synchronized successfully.");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "An error occurred while seeding the database on startup.");
        }
    }

    // 12. HTTP Request Pipeline Configuration
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }
    else
    {
        app.UseDeveloperExceptionPage();
    }

    // Swagger UI exposed for REST API testing
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AssembleX API v1");
        c.RoutePrefix = "swagger";
    });

    app.UseHttpsRedirection();
    app.UseStaticFiles();

    app.UseRouting();

    app.UseAuthentication();
    app.UseUserLockoutCheck();
    app.UseAuthorization();

    app.MapControllerRoute(
        name: "areas",
        pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "AssembleX application terminated unexpectedly.");
}
finally
{
    Log.CloseAndFlush();
}
