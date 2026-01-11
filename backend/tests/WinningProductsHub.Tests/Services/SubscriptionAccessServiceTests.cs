using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using WinningProductsHub.Domain.Entities;
using WinningProductsHub.Domain.Enums;
using WinningProductsHub.Infrastructure.Data;
using WinningProductsHub.Infrastructure.Services;
using Xunit;

namespace WinningProductsHub.Tests.Services;

public class SubscriptionAccessServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly SubscriptionAccessService _service;

    public SubscriptionAccessServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        _context = new AppDbContext(options);
        _service = new SubscriptionAccessService(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    [Fact]
    public async Task HasPremiumAccessAsync_NoSubscription_ReturnsFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User { Id = userId, Email = "test@example.com", PasswordHash = "hash" };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.HasPremiumAccessAsync(userId);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task HasPremiumAccessAsync_ActiveSubscription_ReturnsTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User { Id = userId, Email = "test@example.com", PasswordHash = "hash" };
        var subscription = new Subscription
        {
            UserId = userId,
            Status = SubscriptionStatus.Active,
            CurrentPeriodStart = DateTime.UtcNow.AddDays(-15),
            CurrentPeriodEnd = DateTime.UtcNow.AddDays(15),
            PlanCode = "monthly"
        };
        
        _context.Users.Add(user);
        _context.Subscriptions.Add(subscription);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.HasPremiumAccessAsync(userId);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task HasPremiumAccessAsync_TrialingSubscription_ReturnsTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User { Id = userId, Email = "test@example.com", PasswordHash = "hash" };
        var subscription = new Subscription
        {
            UserId = userId,
            Status = SubscriptionStatus.Trialing,
            CurrentPeriodStart = DateTime.UtcNow.AddDays(-3),
            CurrentPeriodEnd = DateTime.UtcNow.AddDays(4),
            PlanCode = "monthly",
            IsTrialing = true
        };
        
        _context.Users.Add(user);
        _context.Subscriptions.Add(subscription);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.HasPremiumAccessAsync(userId);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task HasPremiumAccessAsync_CanceledButWithinPeriod_ReturnsTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User { Id = userId, Email = "test@example.com", PasswordHash = "hash" };
        var subscription = new Subscription
        {
            UserId = userId,
            Status = SubscriptionStatus.Canceled,
            CurrentPeriodStart = DateTime.UtcNow.AddDays(-15),
            CurrentPeriodEnd = DateTime.UtcNow.AddDays(15),
            PlanCode = "monthly",
            CancelAtPeriodEnd = true
        };
        
        _context.Users.Add(user);
        _context.Subscriptions.Add(subscription);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.HasPremiumAccessAsync(userId);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task HasPremiumAccessAsync_ExpiredSubscription_ReturnsFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User { Id = userId, Email = "test@example.com", PasswordHash = "hash" };
        var subscription = new Subscription
        {
            UserId = userId,
            Status = SubscriptionStatus.Canceled,
            CurrentPeriodStart = DateTime.UtcNow.AddDays(-45),
            CurrentPeriodEnd = DateTime.UtcNow.AddDays(-15),
            PlanCode = "monthly"
        };
        
        _context.Users.Add(user);
        _context.Subscriptions.Add(subscription);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.HasPremiumAccessAsync(userId);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task GetAccessDetailsAsync_ActiveSubscription_ReturnsAccessWithExpiry()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User { Id = userId, Email = "test@example.com", PasswordHash = "hash" };
        var periodEnd = DateTime.UtcNow.AddDays(15);
        var subscription = new Subscription
        {
            UserId = userId,
            Status = SubscriptionStatus.Active,
            CurrentPeriodStart = DateTime.UtcNow.AddDays(-15),
            CurrentPeriodEnd = periodEnd,
            PlanCode = "monthly"
        };
        
        _context.Users.Add(user);
        _context.Subscriptions.Add(subscription);
        await _context.SaveChangesAsync();

        // Act
        var (hasAccess, reason, expiresAt) = await _service.GetAccessDetailsAsync(userId);

        // Assert
        hasAccess.Should().BeTrue();
        reason.Should().BeNull();
        expiresAt.Should().BeCloseTo(periodEnd, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public async Task GetAccessDetailsAsync_NoSubscription_ReturnsNoAccessWithReason()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User { Id = userId, Email = "test@example.com", PasswordHash = "hash" };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Act
        var (hasAccess, reason, expiresAt) = await _service.GetAccessDetailsAsync(userId);

        // Assert
        hasAccess.Should().BeFalse();
        reason.Should().Be("No active subscription");
        expiresAt.Should().BeNull();
    }
}
