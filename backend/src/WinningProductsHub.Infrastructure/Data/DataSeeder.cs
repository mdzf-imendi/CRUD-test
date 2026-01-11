using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Domain.Entities;
using WinningProductsHub.Domain.Enums;

namespace WinningProductsHub.Infrastructure.Data;

public class DataSeeder
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<DataSeeder> _logger;

    public DataSeeder(
        AppDbContext context,
        IPasswordHasher passwordHasher,
        ILogger<DataSeeder> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task SeedAsync(string superAdminEmail, string superAdminPassword)
    {
        await SeedRolesAsync();
        await SeedSuperAdminAsync(superAdminEmail, superAdminPassword);
        await SeedSampleProductsAsync();
    }

    private async Task SeedRolesAsync()
    {
        var roles = new[]
        {
            new Role { Id = Guid.Parse("00000000-0000-0000-0000-000000000001"), Name = "User", Type = RoleType.User, Description = "Normal subscriber" },
            new Role { Id = Guid.Parse("00000000-0000-0000-0000-000000000002"), Name = "Support", Type = RoleType.Support, Description = "Read-only users + subscriptions" },
            new Role { Id = Guid.Parse("00000000-0000-0000-0000-000000000003"), Name = "Admin", Type = RoleType.Admin, Description = "Manage products + view users" },
            new Role { Id = Guid.Parse("00000000-0000-0000-0000-000000000004"), Name = "SuperAdmin", Type = RoleType.SuperAdmin, Description = "Full access" }
        };

        foreach (var role in roles)
        {
            var exists = await _context.Roles.AnyAsync(r => r.Id == role.Id);
            if (!exists)
            {
                _context.Roles.Add(role);
                _logger.LogInformation("Seeded role: {RoleName}", role.Name);
            }
        }

        await _context.SaveChangesAsync();
    }

    private async Task SeedSuperAdminAsync(string email, string password)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            _logger.LogWarning("Super admin credentials not provided. Skipping super admin seed.");
            return;
        }

        var existingAdmin = await _context.Users
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (existingAdmin != null)
        {
            _logger.LogInformation("Super admin already exists: {Email}", email);
            return;
        }

        var superAdminRole = await _context.Roles
            .FirstOrDefaultAsync(r => r.Type == RoleType.SuperAdmin);

        if (superAdminRole == null)
        {
            _logger.LogError("Super admin role not found. Seeding roles first.");
            return;
        }

        var superAdmin = new User
        {
            Email = email,
            PasswordHash = _passwordHasher.Hash(password),
            EmailVerified = true,
            Status = UserStatus.Active,
            FirstName = "Super",
            LastName = "Admin"
        };

        superAdmin.UserRoles.Add(new UserRole
        {
            UserId = superAdmin.Id,
            RoleId = superAdminRole.Id
        });

        _context.Users.Add(superAdmin);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Seeded super admin: {Email}", email);
    }

    private async Task SeedSampleProductsAsync()
    {
        if (await _context.Products.AnyAsync())
        {
            _logger.LogInformation("Products already exist. Skipping sample products seed.");
            return;
        }

        var products = new List<Product>
        {
            new()
            {
                Title = "LED Strip Lights with Remote",
                Description = "Color-changing LED strip lights with wireless remote control. Perfect for room decoration, gaming setups, and ambient lighting.",
                Category = "Home & Garden",
                Tags = new List<string> { "LED", "Lights", "Home Decor", "Gaming" },
                Markets = new List<string> { "US", "UK", "DE", "FR" },
                Platform = "Shopify",
                ScoreDemand = 85,
                ScoreCompetition = 45,
                ScoreMargin = 72,
                PriceMin = 12.99m,
                PriceMax = 29.99m,
                SupplierUrl = "https://example.com/supplier/led-lights",
                IsPublished = true,
                Images = new List<ProductImage>
                {
                    new() { Url = "https://placehold.co/600x400?text=LED+Lights+1", SortOrder = 0 },
                    new() { Url = "https://placehold.co/600x400?text=LED+Lights+2", SortOrder = 1 }
                }
            },
            new()
            {
                Title = "Portable Blender USB Rechargeable",
                Description = "Personal-sized blender that's USB rechargeable. Perfect for smoothies, protein shakes, and baby food on the go.",
                Category = "Kitchen",
                Tags = new List<string> { "Blender", "Portable", "USB", "Health" },
                Markets = new List<string> { "US", "CA", "AU" },
                Platform = "Amazon",
                ScoreDemand = 78,
                ScoreCompetition = 55,
                ScoreMargin = 65,
                PriceMin = 18.99m,
                PriceMax = 34.99m,
                SupplierUrl = "https://example.com/supplier/blender",
                IsPublished = true,
                Images = new List<ProductImage>
                {
                    new() { Url = "https://placehold.co/600x400?text=Blender+1", SortOrder = 0 }
                }
            },
            new()
            {
                Title = "Wireless Phone Charger Stand",
                Description = "Fast wireless charging stand compatible with all Qi-enabled devices. Sleek design for office or bedside.",
                Category = "Electronics",
                Tags = new List<string> { "Wireless", "Charger", "Phone", "Tech" },
                Markets = new List<string> { "US", "UK", "DE", "JP" },
                Platform = "Shopify",
                ScoreDemand = 92,
                ScoreCompetition = 68,
                ScoreMargin = 58,
                PriceMin = 15.99m,
                PriceMax = 39.99m,
                SupplierUrl = "https://example.com/supplier/charger",
                IsPublished = true,
                Images = new List<ProductImage>
                {
                    new() { Url = "https://placehold.co/600x400?text=Charger+1", SortOrder = 0 }
                }
            },
            new()
            {
                Title = "Pet Hair Remover Roller",
                Description = "Reusable lint roller that removes pet hair from furniture, clothes, and car seats without adhesive sheets.",
                Category = "Pet Supplies",
                Tags = new List<string> { "Pet", "Cleaning", "Hair Remover", "Reusable" },
                Markets = new List<string> { "US", "UK", "CA", "AU" },
                Platform = "Amazon",
                ScoreDemand = 88,
                ScoreCompetition = 42,
                ScoreMargin = 78,
                PriceMin = 8.99m,
                PriceMax = 16.99m,
                SupplierUrl = "https://example.com/supplier/pet-roller",
                IsPublished = true,
                Images = new List<ProductImage>
                {
                    new() { Url = "https://placehold.co/600x400?text=Pet+Roller+1", SortOrder = 0 }
                }
            },
            new()
            {
                Title = "Posture Corrector Back Brace",
                Description = "Adjustable posture corrector that provides support and helps improve posture while sitting or standing.",
                Category = "Health & Wellness",
                Tags = new List<string> { "Posture", "Health", "Back Support", "Ergonomic" },
                Markets = new List<string> { "US", "UK", "DE", "FR", "IT" },
                Platform = "Shopify",
                ScoreDemand = 82,
                ScoreCompetition = 52,
                ScoreMargin = 68,
                PriceMin = 14.99m,
                PriceMax = 29.99m,
                SupplierUrl = "https://example.com/supplier/posture",
                IsPublished = true,
                Images = new List<ProductImage>
                {
                    new() { Url = "https://placehold.co/600x400?text=Posture+1", SortOrder = 0 }
                }
            },
            new()
            {
                Title = "Smart Water Bottle with Temperature Display",
                Description = "Insulated water bottle with LED temperature display. Keeps drinks hot or cold for hours.",
                Category = "Sports & Outdoors",
                Tags = new List<string> { "Water Bottle", "Smart", "Temperature", "Fitness" },
                Markets = new List<string> { "US", "UK", "CA" },
                Platform = "Etsy",
                ScoreDemand = 75,
                ScoreCompetition = 38,
                ScoreMargin = 72,
                PriceMin = 22.99m,
                PriceMax = 44.99m,
                SupplierUrl = "https://example.com/supplier/bottle",
                IsPublished = true,
                Images = new List<ProductImage>
                {
                    new() { Url = "https://placehold.co/600x400?text=Bottle+1", SortOrder = 0 }
                }
            },
            new()
            {
                Title = "Silicone Kitchen Utensil Set",
                Description = "Complete 12-piece silicone kitchen utensil set with holder. Heat-resistant and non-stick safe.",
                Category = "Kitchen",
                Tags = new List<string> { "Kitchen", "Utensils", "Silicone", "Cooking" },
                Markets = new List<string> { "US", "UK", "DE", "AU" },
                Platform = "Amazon",
                ScoreDemand = 80,
                ScoreCompetition = 58,
                ScoreMargin = 62,
                PriceMin = 24.99m,
                PriceMax = 49.99m,
                SupplierUrl = "https://example.com/supplier/utensils",
                IsPublished = true,
                Images = new List<ProductImage>
                {
                    new() { Url = "https://placehold.co/600x400?text=Utensils+1", SortOrder = 0 }
                }
            },
            new()
            {
                Title = "Car Phone Mount with Wireless Charger",
                Description = "Automatic clamping car phone mount with fast wireless charging. One-hand operation.",
                Category = "Automotive",
                Tags = new List<string> { "Car", "Phone Mount", "Wireless Charger", "Auto" },
                Markets = new List<string> { "US", "CA", "UK" },
                Platform = "Shopify",
                ScoreDemand = 86,
                ScoreCompetition = 62,
                ScoreMargin = 55,
                PriceMin = 28.99m,
                PriceMax = 54.99m,
                SupplierUrl = "https://example.com/supplier/car-mount",
                IsPublished = true,
                Images = new List<ProductImage>
                {
                    new() { Url = "https://placehold.co/600x400?text=Car+Mount+1", SortOrder = 0 }
                }
            },
            new()
            {
                Title = "Magnetic Eyelashes Kit",
                Description = "Reusable magnetic eyelashes with applicator tool. Easy to apply and natural-looking.",
                Category = "Beauty",
                Tags = new List<string> { "Eyelashes", "Magnetic", "Beauty", "Makeup" },
                Markets = new List<string> { "US", "UK", "FR", "IT", "ES" },
                Platform = "Shopify",
                ScoreDemand = 90,
                ScoreCompetition = 48,
                ScoreMargin = 82,
                PriceMin = 12.99m,
                PriceMax = 24.99m,
                SupplierUrl = "https://example.com/supplier/eyelashes",
                IsPublished = true,
                Images = new List<ProductImage>
                {
                    new() { Url = "https://placehold.co/600x400?text=Eyelashes+1", SortOrder = 0 }
                }
            },
            new()
            {
                Title = "Collapsible Silicone Food Containers",
                Description = "Space-saving collapsible food storage containers. Microwave and dishwasher safe.",
                Category = "Kitchen",
                Tags = new List<string> { "Storage", "Collapsible", "Silicone", "Eco-Friendly" },
                Markets = new List<string> { "US", "UK", "DE", "CA", "AU" },
                Platform = "Amazon",
                ScoreDemand = 77,
                ScoreCompetition = 44,
                ScoreMargin = 70,
                PriceMin = 18.99m,
                PriceMax = 36.99m,
                SupplierUrl = "https://example.com/supplier/containers",
                IsPublished = true,
                Images = new List<ProductImage>
                {
                    new() { Url = "https://placehold.co/600x400?text=Containers+1", SortOrder = 0 }
                }
            }
        };

        _context.Products.AddRange(products);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Seeded {Count} sample products", products.Count);
    }
}
