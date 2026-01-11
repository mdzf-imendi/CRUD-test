using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Infrastructure.Billing;
using WinningProductsHub.Infrastructure.Configuration;
using WinningProductsHub.Infrastructure.Data;
using WinningProductsHub.Infrastructure.Services;

namespace WinningProductsHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Configuration
        services.Configure<JwtSettings>(options => configuration.GetSection("Jwt").Bind(options));
        services.Configure<AppSettings>(options => configuration.GetSection("App").Bind(options));
        services.Configure<SuperAdminSettings>(options => configuration.GetSection("SuperAdmin").Bind(options));
        services.Configure<BillingSettings>(options => configuration.GetSection("Billing").Bind(options));

        // Database
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.EnableRetryOnFailure(3);
            }));

        // Services
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ISubscriptionService, SubscriptionService>();
        services.AddScoped<ISubscriptionAccessService, SubscriptionAccessService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IBillingService, BillingService>();

        // Billing Provider (configurable)
        var billingProvider = configuration.GetSection("Billing:Provider").Value ?? "Mock";
        if (billingProvider.Equals("Stripe", StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<IBillingProvider, StripeBillingProvider>();
        }
        else
        {
            services.AddScoped<IBillingProvider, MockBillingProvider>();
        }

        // Data seeder
        services.AddScoped<DataSeeder>();

        // Quartz (background jobs)
        services.AddQuartz();
        services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);

        return services;
    }
}
