using Microsoft.EntityFrameworkCore;
using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Domain.Enums;
using WinningProductsHub.Infrastructure.Data;

namespace WinningProductsHub.Infrastructure.Services;

/// <summary>
/// Single source of truth for subscription access policy.
/// Policy:
/// - subscription.status in {Active, Trialing} AND current_period_end > now => premium access
/// - If canceled but still within paid period => premium access until current_period_end
/// - Otherwise => preview only
/// </summary>
public class SubscriptionAccessService : ISubscriptionAccessService
{
    private readonly AppDbContext _context;

    public SubscriptionAccessService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> HasPremiumAccessAsync(Guid userId)
    {
        var (hasAccess, _, _) = await GetAccessDetailsAsync(userId);
        return hasAccess;
    }

    public async Task<(bool HasAccess, string? Reason, DateTime? ExpiresAt)> GetAccessDetailsAsync(Guid userId)
    {
        var subscription = await _context.Subscriptions
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CurrentPeriodEnd)
            .FirstOrDefaultAsync();

        if (subscription == null)
        {
            return (false, "No active subscription", null);
        }

        var now = DateTime.UtcNow;

        // Check if subscription is active or trialing
        if ((subscription.Status == SubscriptionStatus.Active || 
             subscription.Status == SubscriptionStatus.Trialing) &&
            subscription.CurrentPeriodEnd > now)
        {
            return (true, null, subscription.CurrentPeriodEnd);
        }

        // Check if canceled but still within paid period
        if (subscription.Status == SubscriptionStatus.Canceled &&
            subscription.CurrentPeriodEnd > now)
        {
            return (true, "Subscription canceled, access until period end", subscription.CurrentPeriodEnd);
        }

        // Check for past due - may still have limited access
        if (subscription.Status == SubscriptionStatus.PastDue &&
            subscription.CurrentPeriodEnd > now)
        {
            return (true, "Payment past due, please update payment method", subscription.CurrentPeriodEnd);
        }

        return (false, "Subscription expired", subscription.CurrentPeriodEnd);
    }
}
