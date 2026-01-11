using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using FluentValidation;

namespace WinningProductsHub.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        // Add MediatR or Services here
        return services;
    }
}
