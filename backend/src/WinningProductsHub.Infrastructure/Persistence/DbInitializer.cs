using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using WinningProductsHub.Domain.Entities;

namespace WinningProductsHub.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        // Apply migrations
        await context.Database.MigrateAsync();

        // Seed Super Admin
        var superAdminEmail = configuration["SuperAdmin:Email"];
        var superAdminPassword = configuration["SuperAdmin:Password"];

        if (!string.IsNullOrEmpty(superAdminEmail) && !await context.Users.AnyAsync(u => u.Email == superAdminEmail))
        {
            var superAdminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "SUPER_ADMIN");
            if (superAdminRole != null)
            {
                var user = new User
                {
                    Email = superAdminEmail,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(superAdminPassword),
                    EmailVerified = true,
                    IsActive = true
                };

                user.UserRoles.Add(new UserRole { RoleId = superAdminRole.Id });
                context.Users.Add(user);
                await context.SaveChangesAsync();
            }
        }
        
        // Seed Sample Products
        if (!await context.Products.AnyAsync())
        {
            var adminUser = await context.Users.FirstOrDefaultAsync(u => u.Email == superAdminEmail);
            var adminId = adminUser?.Id ?? Guid.NewGuid();

            var products = new List<Product>();
            for (int i = 1; i <= 10; i++)
            {
                products.Add(new Product
                {
                    Title = $"Winning Product {i}",
                    Description = $"This is a great product description for product {i}. It has high demand and low competition.",
                    Category = i % 2 == 0 ? "Electronics" : "Home & Garden",
                    Tags = new[] { "trending", "viral", "dropshipping" },
                    Markets = new[] { "US", "UK", "CA" },
                    Platform = "Shopify",
                    ScoreDemand = 80 + i,
                    ScoreCompetition = 20 + i,
                    ScoreMargin = 50,
                    PriceMin = 10.00m * i,
                    PriceMax = 20.00m * i,
                    SupplierUrl = "https://aliexpress.com/item/123",
                    IsPublished = true,
                    CreatedBy = adminId
                });
            }
            context.Products.AddRange(products);
            await context.SaveChangesAsync();
        }
    }
}
