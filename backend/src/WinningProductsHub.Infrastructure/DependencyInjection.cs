using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using FluentValidation;
using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Infrastructure.Services;
using WinningProductsHub.Infrastructure.Persistence;

namespace WinningProductsHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ISubscriptionAccessService, SubscriptionAccessService>();
        services.AddScoped<IBillingProvider, WinningProductsHub.Infrastructure.Services.Billing.MockBillingProvider>();

        return services;
    }
}
