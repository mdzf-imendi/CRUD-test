namespace WinningProductsHub.Application.Interfaces;

/// <summary>
/// Single source of truth for subscription access policy
/// </summary>
public interface ISubscriptionAccessService
{
    /// <summary>
    /// Checks if the user has premium access based on subscription status
    /// Policy: subscription.status in {active, trialing} AND current_period_end > now
    /// OR canceled but still within paid period => premium access until current_period_end
    /// </summary>
    Task<bool> HasPremiumAccessAsync(Guid userId);
    
    /// <summary>
    /// Gets detailed access information
    /// </summary>
    Task<(bool HasAccess, string? Reason, DateTime? ExpiresAt)> GetAccessDetailsAsync(Guid userId);
}
