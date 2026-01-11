using Microsoft.EntityFrameworkCore;
using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Infrastructure.Persistence;

namespace WinningProductsHub.Infrastructure.Services;

public class SubscriptionAccessService : ISubscriptionAccessService
{
    private readonly AppDbContext _context;

    public SubscriptionAccessService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> HasPremiumAccessAsync(Guid userId)
    {
        var subscription = await _context.Subscriptions
            .OrderByDescending(s => s.CreatedAt)
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (subscription == null) return false;

        var now = DateTime.UtcNow;

        // Logic:
        // Active or Trialing AND Not Expired
        if ((subscription.Status == "active" || subscription.Status == "trialing") && subscription.CurrentPeriodEnd > now)
        {
            return true;
        }

        // Canceled but still in period
        if (subscription.Status == "canceled" && subscription.CurrentPeriodEnd > now)
        {
            return true;
        }

        return false;
    }
}
