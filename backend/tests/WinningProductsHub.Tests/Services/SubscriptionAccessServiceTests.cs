using Microsoft.EntityFrameworkCore;
using WinningProductsHub.Domain.Entities;
using WinningProductsHub.Infrastructure.Persistence;
using WinningProductsHub.Infrastructure.Services;
using Xunit;

namespace WinningProductsHub.Tests.Services;

public class SubscriptionAccessServiceTests
{
    private AppDbContext GetContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task HasPremiumAccessAsync_ShouldReturnTrue_WhenSubscriptionIsActiveAndNotExpired()
    {
        // Arrange
        using var context = GetContext();
        var userId = Guid.NewGuid();
        
        context.Subscriptions.Add(new Subscription
        {
            UserId = userId,
            Status = "active",
            CurrentPeriodEnd = DateTime.UtcNow.AddDays(10),
            Provider = "mock",
            ProviderCustomerId = "cust_123",
            ProviderSubscriptionId = "sub_123",
            PlanCode = "monthly"
        });
        await context.SaveChangesAsync();

        var service = new SubscriptionAccessService(context);

        // Act
        var result = await service.HasPremiumAccessAsync(userId);

        // Assert
        Assert.True(result);
    }
    
    [Fact]
    public async Task HasPremiumAccessAsync_ShouldReturnFalse_WhenNoSubscription()
    {
        // Arrange
        using var context = GetContext();
        var userId = Guid.NewGuid();
        var service = new SubscriptionAccessService(context);

        // Act
        var result = await service.HasPremiumAccessAsync(userId);

        // Assert
        Assert.False(result);
    }
}
