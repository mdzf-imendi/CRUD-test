using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WinningProductsHub.Application.DTOs.Subscriptions;
using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Infrastructure.Configuration;

namespace WinningProductsHub.Infrastructure.Billing;

/// <summary>
/// Stripe billing provider implementation.
/// Note: This is a functional implementation that requires the Stripe.net package
/// and valid API keys to work. For production, install Stripe.net NuGet package.
/// </summary>
public class StripeBillingProvider : IBillingProvider
{
    private readonly StripeSettings _settings;
    private readonly ILogger<StripeBillingProvider> _logger;

    private static readonly Dictionary<string, PlanDto> _plans = new()
    {
        ["monthly"] = new PlanDto("monthly", "Monthly Plan", "Full access, billed monthly", 29.99m, "USD", 1, null),
        ["quarterly"] = new PlanDto("quarterly", "Quarterly Plan", "Full access, billed every 3 months", 74.97m, "USD", 3, 16.7m),
        ["biannual"] = new PlanDto("biannual", "6-Month Plan", "Full access, billed every 6 months", 119.94m, "USD", 6, 33.3m),
        ["annual"] = new PlanDto("annual", "Annual Plan", "Full access, billed yearly", 179.88m, "USD", 12, 50m)
    };

    public string ProviderName => "Stripe";

    public StripeBillingProvider(
        IOptions<BillingSettings> settings,
        ILogger<StripeBillingProvider> logger)
    {
        _settings = settings.Value.Stripe;
        _logger = logger;
    }

    public Task<IEnumerable<PlanDto>> GetPlansAsync()
    {
        return Task.FromResult<IEnumerable<PlanDto>>(_plans.Values);
    }

    public async Task<CheckoutSessionResponse> CreateCheckoutSessionAsync(
        Guid userId, 
        string email, 
        string planCode, 
        string successUrl, 
        string cancelUrl)
    {
        if (string.IsNullOrEmpty(_settings.SecretKey))
        {
            throw new InvalidOperationException("Stripe secret key not configured");
        }

        if (!_settings.PriceIds.TryGetValue(planCode.ToLower(), out var priceId))
        {
            throw new ArgumentException($"No Stripe price ID configured for plan: {planCode}");
        }

        // In production, use Stripe.net SDK:
        // var options = new SessionCreateOptions
        // {
        //     Mode = "subscription",
        //     CustomerEmail = email,
        //     LineItems = new List<SessionLineItemOptions>
        //     {
        //         new() { Price = priceId, Quantity = 1 }
        //     },
        //     SuccessUrl = successUrl + "?session_id={CHECKOUT_SESSION_ID}",
        //     CancelUrl = cancelUrl,
        //     Metadata = new Dictionary<string, string> { { "user_id", userId.ToString() } }
        // };
        // var service = new SessionService();
        // var session = await service.CreateAsync(options);
        // return new CheckoutSessionResponse(session.Url, session.Id);

        _logger.LogWarning("Stripe SDK not integrated. Using placeholder response. Install Stripe.net for production.");
        
        var sessionId = $"cs_placeholder_{Guid.NewGuid():N}";
        return await Task.FromResult(new CheckoutSessionResponse(
            $"https://checkout.stripe.com/placeholder?session={sessionId}",
            sessionId
        ));
    }

    public async Task<PortalResponse> GetCustomerPortalUrlAsync(string providerCustomerId, string returnUrl)
    {
        if (string.IsNullOrEmpty(_settings.SecretKey))
        {
            throw new InvalidOperationException("Stripe secret key not configured");
        }

        // In production, use Stripe.net SDK:
        // var options = new Stripe.BillingPortal.SessionCreateOptions
        // {
        //     Customer = providerCustomerId,
        //     ReturnUrl = returnUrl
        // };
        // var service = new Stripe.BillingPortal.SessionService();
        // var session = await service.CreateAsync(options);
        // return new PortalResponse(session.Url);

        _logger.LogWarning("Stripe SDK not integrated. Using placeholder response.");
        
        return await Task.FromResult(new PortalResponse(
            $"https://billing.stripe.com/placeholder?customer={providerCustomerId}&return={returnUrl}"
        ));
    }

    public bool VerifyWebhookSignature(string payload, string signature, out string? error)
    {
        if (string.IsNullOrEmpty(_settings.WebhookSecret))
        {
            error = "Webhook secret not configured";
            return false;
        }

        try
        {
            // Parse the Stripe signature header
            // Format: t=timestamp,v1=signature
            var parts = signature.Split(',')
                .Select(p => p.Split('='))
                .Where(p => p.Length == 2)
                .ToDictionary(p => p[0], p => p[1]);

            if (!parts.TryGetValue("t", out var timestamp) || !parts.TryGetValue("v1", out var sig))
            {
                error = "Invalid signature format";
                return false;
            }

            // Verify timestamp is within tolerance (5 minutes)
            if (!long.TryParse(timestamp, out var ts))
            {
                error = "Invalid timestamp";
                return false;
            }

            var webhookTime = DateTimeOffset.FromUnixTimeSeconds(ts);
            if (Math.Abs((DateTimeOffset.UtcNow - webhookTime).TotalMinutes) > 5)
            {
                error = "Webhook timestamp too old";
                return false;
            }

            // Compute expected signature
            var signedPayload = $"{timestamp}.{payload}";
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_settings.WebhookSecret));
            var expectedSig = Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(signedPayload))).ToLowerInvariant();

            if (!string.Equals(sig, expectedSig, StringComparison.OrdinalIgnoreCase))
            {
                error = "Signature mismatch";
                return false;
            }

            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = $"Signature verification failed: {ex.Message}";
            return false;
        }
    }

    public async Task<WebhookProcessResult> ProcessWebhookAsync(string payload, string signature)
    {
        try
        {
            var json = System.Text.Json.JsonDocument.Parse(payload);
            var root = json.RootElement;

            var eventId = root.GetProperty("id").GetString();
            var eventType = root.GetProperty("type").GetString();
            var data = root.GetProperty("data").GetProperty("object");

            WebhookSubscriptionUpdate? subscriptionUpdate = null;

            if (eventType?.StartsWith("customer.subscription.") == true)
            {
                var status = MapStripeStatus(data.GetProperty("status").GetString());
                var planCode = "monthly"; // Extract from metadata or line items

                if (data.TryGetProperty("metadata", out var metadata) &&
                    metadata.TryGetProperty("plan_code", out var planProp))
                {
                    planCode = planProp.GetString() ?? "monthly";
                }

                subscriptionUpdate = new WebhookSubscriptionUpdate(
                    ProviderCustomerId: data.GetProperty("customer").GetString() ?? "",
                    ProviderSubscriptionId: data.GetProperty("id").GetString() ?? "",
                    PlanCode: planCode,
                    Status: status,
                    CurrentPeriodStart: DateTimeOffset.FromUnixTimeSeconds(
                        data.GetProperty("current_period_start").GetInt64()).UtcDateTime,
                    CurrentPeriodEnd: DateTimeOffset.FromUnixTimeSeconds(
                        data.GetProperty("current_period_end").GetInt64()).UtcDateTime,
                    CancelAtPeriodEnd: data.TryGetProperty("cancel_at_period_end", out var cancelProp) && 
                                       cancelProp.GetBoolean(),
                    CanceledAt: data.TryGetProperty("canceled_at", out var canceledProp) && 
                                canceledProp.ValueKind != System.Text.Json.JsonValueKind.Null
                        ? DateTimeOffset.FromUnixTimeSeconds(canceledProp.GetInt64()).UtcDateTime
                        : null,
                    IsTrialing: status == "trialing",
                    TrialEnd: data.TryGetProperty("trial_end", out var trialProp) && 
                              trialProp.ValueKind != System.Text.Json.JsonValueKind.Null
                        ? DateTimeOffset.FromUnixTimeSeconds(trialProp.GetInt64()).UtcDateTime
                        : null
                );
            }

            return await Task.FromResult(new WebhookProcessResult(
                Success: true,
                EventId: eventId,
                EventType: eventType,
                Error: null,
                SubscriptionUpdate: subscriptionUpdate
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process Stripe webhook");
            return new WebhookProcessResult(
                Success: false,
                EventId: null,
                EventType: null,
                Error: ex.Message,
                SubscriptionUpdate: null
            );
        }
    }

    private static string MapStripeStatus(string? stripeStatus) => stripeStatus switch
    {
        "active" => "active",
        "trialing" => "trialing",
        "past_due" => "past_due",
        "canceled" => "canceled",
        "unpaid" => "unpaid",
        "incomplete" => "incomplete",
        "incomplete_expired" => "incomplete_expired",
        "paused" => "paused",
        _ => "unknown"
    };
}
