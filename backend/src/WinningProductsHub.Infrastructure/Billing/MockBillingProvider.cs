using Microsoft.Extensions.Logging;
using WinningProductsHub.Application.DTOs.Subscriptions;
using WinningProductsHub.Application.Interfaces;

namespace WinningProductsHub.Infrastructure.Billing;

/// <summary>
/// Mock billing provider for local development and testing.
/// Simulates subscription flows without connecting to real payment providers.
/// </summary>
public class MockBillingProvider : IBillingProvider
{
    private readonly ILogger<MockBillingProvider> _logger;
    private static readonly Dictionary<string, PlanDto> _plans = new()
    {
        ["monthly"] = new PlanDto("monthly", "Monthly Plan", "Full access, billed monthly", 29.99m, "USD", 1, null),
        ["quarterly"] = new PlanDto("quarterly", "Quarterly Plan", "Full access, billed every 3 months", 74.97m, "USD", 3, 16.7m),
        ["biannual"] = new PlanDto("biannual", "6-Month Plan", "Full access, billed every 6 months", 119.94m, "USD", 6, 33.3m),
        ["annual"] = new PlanDto("annual", "Annual Plan", "Full access, billed yearly", 179.88m, "USD", 12, 50m)
    };

    public string ProviderName => "Mock";

    public MockBillingProvider(ILogger<MockBillingProvider> logger)
    {
        _logger = logger;
    }

    public Task<IEnumerable<PlanDto>> GetPlansAsync()
    {
        return Task.FromResult<IEnumerable<PlanDto>>(_plans.Values);
    }

    public Task<CheckoutSessionResponse> CreateCheckoutSessionAsync(
        Guid userId, 
        string email, 
        string planCode, 
        string successUrl, 
        string cancelUrl)
    {
        if (!_plans.ContainsKey(planCode.ToLower()))
        {
            throw new ArgumentException($"Invalid plan code: {planCode}");
        }

        var sessionId = $"mock_session_{Guid.NewGuid():N}";
        
        // In mock mode, we append parameters to simulate a successful checkout
        var checkoutUrl = $"{successUrl}?session_id={sessionId}&mock=true&user_id={userId}&plan={planCode}";
        
        _logger.LogInformation(
            "📦 Mock Checkout Session Created:\n  SessionId: {SessionId}\n  User: {Email}\n  Plan: {Plan}\n  URL: {Url}",
            sessionId, email, planCode, checkoutUrl);

        return Task.FromResult(new CheckoutSessionResponse(checkoutUrl, sessionId));
    }

    public Task<PortalResponse> GetCustomerPortalUrlAsync(string providerCustomerId, string returnUrl)
    {
        // Return a mock portal URL
        var portalUrl = $"{returnUrl}?mock_portal=true&customer={providerCustomerId}";
        
        _logger.LogInformation(
            "📦 Mock Customer Portal URL:\n  Customer: {CustomerId}\n  URL: {Url}",
            providerCustomerId, portalUrl);

        return Task.FromResult(new PortalResponse(portalUrl));
    }

    public bool VerifyWebhookSignature(string payload, string signature, out string? error)
    {
        // In mock mode, accept any signature that starts with "mock_" or is empty
        if (string.IsNullOrEmpty(signature) || signature.StartsWith("mock_"))
        {
            error = null;
            return true;
        }

        error = "Invalid mock signature. Use 'mock_signature' or leave empty for testing.";
        return false;
    }

    public Task<WebhookProcessResult> ProcessWebhookAsync(string payload, string signature)
    {
        try
        {
            // Parse the mock webhook payload
            // Expected format: { "event": "...", "data": { ... } }
            var json = System.Text.Json.JsonDocument.Parse(payload);
            var root = json.RootElement;
            
            var eventType = root.GetProperty("event").GetString() ?? "unknown";
            var eventId = root.TryGetProperty("event_id", out var idProp) 
                ? idProp.GetString() 
                : $"mock_evt_{Guid.NewGuid():N}";

            WebhookSubscriptionUpdate? subscriptionUpdate = null;

            if (eventType.Contains("subscription") && root.TryGetProperty("data", out var data))
            {
                var now = DateTime.UtcNow;
                var planCode = data.TryGetProperty("plan_code", out var planProp) 
                    ? planProp.GetString() ?? "monthly" 
                    : "monthly";
                
                var durationMonths = _plans.TryGetValue(planCode.ToLower(), out var plan) ? plan.DurationMonths : 1;
                
                subscriptionUpdate = new WebhookSubscriptionUpdate(
                    ProviderCustomerId: data.TryGetProperty("customer_id", out var custProp) 
                        ? custProp.GetString() ?? $"mock_cust_{Guid.NewGuid():N}" 
                        : $"mock_cust_{Guid.NewGuid():N}",
                    ProviderSubscriptionId: data.TryGetProperty("subscription_id", out var subProp) 
                        ? subProp.GetString() ?? $"mock_sub_{Guid.NewGuid():N}" 
                        : $"mock_sub_{Guid.NewGuid():N}",
                    PlanCode: planCode,
                    Status: data.TryGetProperty("status", out var statusProp) 
                        ? statusProp.GetString() ?? "active" 
                        : "active",
                    CurrentPeriodStart: now,
                    CurrentPeriodEnd: now.AddMonths(durationMonths),
                    CancelAtPeriodEnd: data.TryGetProperty("cancel_at_period_end", out var cancelProp) && cancelProp.GetBoolean(),
                    CanceledAt: null,
                    IsTrialing: data.TryGetProperty("is_trialing", out var trialProp) && trialProp.GetBoolean(),
                    TrialEnd: null
                );
            }

            _logger.LogInformation(
                "📦 Mock Webhook Processed:\n  EventId: {EventId}\n  EventType: {EventType}",
                eventId, eventType);

            return Task.FromResult(new WebhookProcessResult(
                Success: true,
                EventId: eventId,
                EventType: eventType,
                Error: null,
                SubscriptionUpdate: subscriptionUpdate
            ));
        }
        catch (Exception ex)
        {
            return Task.FromResult(new WebhookProcessResult(
                Success: false,
                EventId: null,
                EventType: null,
                Error: $"Failed to parse mock webhook: {ex.Message}",
                SubscriptionUpdate: null
            ));
        }
    }
}
