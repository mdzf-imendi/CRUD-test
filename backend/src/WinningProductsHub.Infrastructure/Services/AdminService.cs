using Microsoft.EntityFrameworkCore;
using WinningProductsHub.Application.DTOs.Admin;
using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Domain.Enums;
using WinningProductsHub.Infrastructure.Data;

namespace WinningProductsHub.Infrastructure.Services;

public class AdminService : IAdminService
{
    private readonly AppDbContext _context;

    public AdminService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardMetricsDto> GetDashboardMetricsAsync()
    {
        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var totalUsers = await _context.Users.CountAsync();
        
        var activeSubscribers = await _context.Subscriptions
            .Where(s => (s.Status == SubscriptionStatus.Active || s.Status == SubscriptionStatus.Trialing) &&
                        s.CurrentPeriodEnd > now)
            .Select(s => s.UserId)
            .Distinct()
            .CountAsync();

        var productCount = await _context.Products.CountAsync();

        var newUsersThisMonth = await _context.Users
            .Where(u => u.CreatedAt >= startOfMonth)
            .CountAsync();

        var newSubscribersThisMonth = await _context.Subscriptions
            .Where(s => s.CreatedAt >= startOfMonth)
            .Select(s => s.UserId)
            .Distinct()
            .CountAsync();

        // Calculate MRR based on active subscriptions
        var mrr = await CalculateMrrAsync();

        return new DashboardMetricsDto(
            totalUsers,
            activeSubscribers,
            mrr,
            productCount,
            newUsersThisMonth,
            newSubscribersThisMonth
        );
    }

    private async Task<decimal> CalculateMrrAsync()
    {
        var now = DateTime.UtcNow;
        
        var activeSubscriptions = await _context.Subscriptions
            .Where(s => (s.Status == SubscriptionStatus.Active || s.Status == SubscriptionStatus.Trialing) &&
                        s.CurrentPeriodEnd > now)
            .ToListAsync();

        // Plan prices (monthly equivalent)
        var planPrices = new Dictionary<string, decimal>
        {
            { "monthly", 29.99m },
            { "quarterly", 24.99m }, // Per month
            { "biannual", 19.99m },  // Per month
            { "annual", 14.99m }     // Per month
        };

        var mrr = activeSubscriptions
            .Select(s => planPrices.GetValueOrDefault(s.PlanCode.ToLower(), 0))
            .Sum();

        return mrr;
    }
}
