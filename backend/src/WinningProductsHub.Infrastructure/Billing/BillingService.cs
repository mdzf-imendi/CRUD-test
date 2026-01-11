using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WinningProductsHub.Application.Common;
using WinningProductsHub.Application.DTOs.Subscriptions;
using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Domain.Entities;
using WinningProductsHub.Domain.Enums;
using WinningProductsHub.Infrastructure.Data;

namespace WinningProductsHub.Infrastructure.Billing;

public class BillingService : IBillingService
{
    private readonly IBillingProvider _billingProvider;
    private readonly AppDbContext _context;
    private readonly IAuditService _auditService;
    private readonly ILogger<BillingService> _logger;

    public BillingService(
        IBillingProvider billingProvider,
        AppDbContext context,
        IAuditService auditService,
        ILogger<BillingService> logger)
    {
        _billingProvider = billingProvider;
        _context = context;
        _auditService = auditService;
        _logger = logger;
    }

    public async Task<IEnumerable<PlanDto>> GetPlansAsync()
    {
        return await _billingProvider.GetPlansAsync();
    }

    public async Task<Result<CheckoutSessionResponse>> CreateCheckoutSessionAsync(
        Guid userId, 
        string planCode, 
        string successUrl, 
        string cancelUrl)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            return Result<CheckoutSessionResponse>.Failure("User not found", 404);
        }

        try
        {
            var response = await _billingProvider.CreateCheckoutSessionAsync(
                userId, user.Email, planCode, successUrl, cancelUrl);

            await _auditService.LogAsync(userId, "CHECKOUT_SESSION_CREATED", "Subscription", null,
                new Dictionary<string, object>
                {
                    { "planCode", planCode },
                    { "sessionId", response.SessionId }
                });

            return Result<CheckoutSessionResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create checkout session for user {UserId}", userId);
            return Result<CheckoutSessionResponse>.Failure("Failed to create checkout session", 500);
        }
    }

    public async Task<Result<PortalResponse>> GetCustomerPortalUrlAsync(Guid userId, string returnUrl)
    {
        var subscription = await _context.Subscriptions
            .Where(s => s.UserId == userId && s.ProviderCustomerId != null)
            .OrderByDescending(s => s.CurrentPeriodEnd)
            .FirstOrDefaultAsync();

        if (subscription?.ProviderCustomerId == null)
        {
            return Result<PortalResponse>.Failure("No subscription found", 404);
        }

        try
        {
            var response = await _billingProvider.GetCustomerPortalUrlAsync(
                subscription.ProviderCustomerId, returnUrl);

            return Result<PortalResponse>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get customer portal URL for user {UserId}", userId);
            return Result<PortalResponse>.Failure("Failed to get customer portal URL", 500);
        }
    }

    public async Task<Result> ProcessWebhookAsync(string payload, string signature)
    {
        // Verify signature
        if (!_billingProvider.VerifyWebhookSignature(payload, signature, out var verifyError))
        {
            _logger.LogWarning("Webhook signature verification failed: {Error}", verifyError);
            return Result.Failure($"Signature verification failed: {verifyError}", 401);
        }

        // Process the webhook
        var result = await _billingProvider.ProcessWebhookAsync(payload, signature);

        if (!result.Success)
        {
            _logger.LogError("Webhook processing failed: {Error}", result.Error);
            return Result.Failure($"Webhook processing failed: {result.Error}", 400);
        }

        // Check for duplicate event (idempotency)
        if (!string.IsNullOrEmpty(result.EventId))
        {
            var existingEvent = await _context.ProcessedWebhookEvents
                .FirstOrDefaultAsync(e => e.Provider == _billingProvider.ProviderName && 
                                          e.EventId == result.EventId);

            if (existingEvent != null)
            {
                _logger.LogInformation("Duplicate webhook event {EventId} ignored", result.EventId);
                return Result.Success();
            }

            // Record the event
            _context.ProcessedWebhookEvents.Add(new ProcessedWebhookEvent
            {
                EventId = result.EventId,
                Provider = _billingProvider.ProviderName,
                EventType = result.EventType ?? "unknown"
            });
        }

        // Process subscription update if present
        if (result.SubscriptionUpdate != null)
        {
            await ProcessSubscriptionUpdateAsync(result.SubscriptionUpdate);
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Webhook processed successfully: EventId={EventId}, EventType={EventType}",
            result.EventId, result.EventType);

        return Result.Success();
    }

    private async Task ProcessSubscriptionUpdateAsync(WebhookSubscriptionUpdate update)
    {
        // Find user by provider customer ID
        var subscription = await _context.Subscriptions
            .FirstOrDefaultAsync(s => s.ProviderSubscriptionId == update.ProviderSubscriptionId);

        if (subscription == null)
        {
            // This might be a new subscription - try to find user by customer ID
            // In a real implementation, you'd have stored the user_id in metadata during checkout
            _logger.LogWarning(
                "Subscription not found for provider subscription ID: {SubscriptionId}. " +
                "For mock testing, create the subscription via the checkout callback.",
                update.ProviderSubscriptionId);
            return;
        }

        // Update subscription fields
        subscription.PlanCode = update.PlanCode;
        subscription.Status = MapStatus(update.Status);
        subscription.CurrentPeriodStart = update.CurrentPeriodStart;
        subscription.CurrentPeriodEnd = update.CurrentPeriodEnd;
        subscription.CancelAtPeriodEnd = update.CancelAtPeriodEnd;
        subscription.CanceledAt = update.CanceledAt;
        subscription.IsTrialing = update.IsTrialing;
        subscription.TrialEnd = update.TrialEnd;

        await _auditService.LogAsync(subscription.UserId, "SUBSCRIPTION_UPDATED", "Subscription", 
            subscription.Id.ToString(),
            new Dictionary<string, object>
            {
                { "status", update.Status },
                { "planCode", update.PlanCode },
                { "currentPeriodEnd", update.CurrentPeriodEnd.ToString("O") }
            });
    }

    private static SubscriptionStatus MapStatus(string status) => status.ToLower() switch
    {
        "active" => SubscriptionStatus.Active,
        "trialing" => SubscriptionStatus.Trialing,
        "past_due" => SubscriptionStatus.PastDue,
        "canceled" => SubscriptionStatus.Canceled,
        "unpaid" => SubscriptionStatus.Unpaid,
        "incomplete" => SubscriptionStatus.Incomplete,
        "incomplete_expired" => SubscriptionStatus.IncompleteExpired,
        "paused" => SubscriptionStatus.Paused,
        _ => SubscriptionStatus.Active
    };
}
