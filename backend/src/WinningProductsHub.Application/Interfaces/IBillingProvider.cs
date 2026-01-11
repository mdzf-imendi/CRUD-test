using WinningProductsHub.Application.DTOs.Subscriptions;

namespace WinningProductsHub.Application.Interfaces;

public interface IBillingProvider
{
    string ProviderName { get; }
    
    /// <summary>
    /// Gets available subscription plans
    /// </summary>
    Task<IEnumerable<PlanDto>> GetPlansAsync();
    
    /// <summary>
    /// Creates a checkout session for a new subscription
    /// </summary>
    Task<CheckoutSessionResponse> CreateCheckoutSessionAsync(
        Guid userId, 
        string email, 
        string planCode, 
        string successUrl, 
        string cancelUrl);
    
    /// <summary>
    /// Gets the customer portal URL for managing subscription
    /// </summary>
    Task<PortalResponse> GetCustomerPortalUrlAsync(string providerCustomerId, string returnUrl);
    
    /// <summary>
    /// Verifies webhook signature
    /// </summary>
    bool VerifyWebhookSignature(string payload, string signature, out string? error);
    
    /// <summary>
    /// Processes a webhook event
    /// </summary>
    Task<WebhookProcessResult> ProcessWebhookAsync(string payload, string signature);
}

public record WebhookProcessResult(
    bool Success,
    string? EventId,
    string? EventType,
    string? Error,
    WebhookSubscriptionUpdate? SubscriptionUpdate
);

public record WebhookSubscriptionUpdate(
    string ProviderCustomerId,
    string ProviderSubscriptionId,
    string PlanCode,
    string Status,
    DateTime CurrentPeriodStart,
    DateTime CurrentPeriodEnd,
    bool CancelAtPeriodEnd,
    DateTime? CanceledAt,
    bool IsTrialing,
    DateTime? TrialEnd
);
