using Microsoft.EntityFrameworkCore;
using WinningProductsHub.Domain.Entities;

namespace WinningProductsHub.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductImage> ProductImages { get; set; }
    public DbSet<Favorite> Favorites { get; set; }
    public DbSet<ProductNote> ProductNotes { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // UserRole Composite Key
        modelBuilder.Entity<UserRole>()
            .HasKey(ur => new { ur.UserId, ur.RoleId });

        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(ur => ur.UserId);

        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId);

        // Favorite Composite Key
        modelBuilder.Entity<Favorite>()
            .HasKey(f => new { f.UserId, f.ProductId });

        // Product JSONB arrays
        modelBuilder.Entity<Product>()
            .Property(p => p.Tags)
            .HasColumnType("jsonb");

        modelBuilder.Entity<Product>()
            .Property(p => p.Markets)
            .HasColumnType("jsonb");
            
        // AuditLog Metadata JSONB
        modelBuilder.Entity<AuditLog>()
            .Property(a => a.MetadataJson)
            .HasColumnType("jsonb");

        // Seed Roles
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "SUPER_ADMIN" },
            new Role { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "ADMIN" },
            new Role { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "USER" },
            new Role { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Name = "SUPPORT" }
        );
    }
}
