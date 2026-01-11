using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using WinningProductsHub.Application.DTOs.Subscriptions;
using WinningProductsHub.Application.Interfaces;

namespace WinningProductsHub.Api.Endpoints;

public static class BillingEndpoints
{
    public static void MapBillingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/billing").WithTags("Billing");

        group.MapGet("/plans", GetPlans)
            .WithName("GetPlans")
            .WithDescription("Get available subscription plans")
            .Produces<IEnumerable<PlanDto>>();

        group.MapPost("/checkout-session", CreateCheckoutSession)
            .WithName("CreateCheckoutSession")
            .WithDescription("Create a checkout session for subscription")
            .RequireAuthorization()
            .Produces<CheckoutSessionResponse>()
            .ProducesProblem(400);

        group.MapGet("/portal", GetCustomerPortal)
            .WithName("GetCustomerPortal")
            .WithDescription("Get customer portal URL for managing subscription")
            .RequireAuthorization()
            .Produces<PortalResponse>()
            .ProducesProblem(404);

        group.MapGet("/subscription", GetSubscription)
            .WithName("GetSubscription")
            .WithDescription("Get current user's subscription")
            .RequireAuthorization()
            .Produces<SubscriptionDto>()
            .ProducesProblem(404);

        group.MapGet("/access", CheckAccess)
            .WithName("CheckAccess")
            .WithDescription("Check current user's subscription access status")
            .RequireAuthorization()
            .Produces<SubscriptionAccessDto>();

        group.MapPost("/webhooks/{provider}", HandleWebhook)
            .WithName("HandleWebhook")
            .WithDescription("Handle billing provider webhooks")
            .Produces(200)
            .ProducesProblem(400)
            .ProducesProblem(401);

        // Mock checkout callback for testing
        group.MapGet("/checkout/callback", HandleMockCheckoutCallback)
            .WithName("HandleMockCheckoutCallback")
            .WithDescription("Handle mock checkout callback (for testing)")
            .Produces(200);
    }

    private static async Task<IResult> GetPlans(IBillingService billingService)
    {
        var plans = await billingService.GetPlansAsync();
        return Results.Ok(plans);
    }

    private static async Task<IResult> CreateCheckoutSession(
        [FromBody] CheckoutSessionRequest request,
        ClaimsPrincipal user,
        IBillingService billingService,
        IConfiguration configuration)
    {
        var userId = GetUserId(user);
        if (userId == null) return Results.Unauthorized();

        var frontendUrl = configuration.GetValue<string>("App:FrontendUrl") ?? "http://localhost:4200";
        var successUrl = $"{frontendUrl}/billing/success";
        var cancelUrl = $"{frontendUrl}/billing/cancel";

        var result = await billingService.CreateCheckoutSessionAsync(
            userId.Value, request.PlanCode, successUrl, cancelUrl);

        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 400);
    }

    private static async Task<IResult> GetCustomerPortal(
        ClaimsPrincipal user,
        IBillingService billingService,
        IConfiguration configuration)
    {
        var userId = GetUserId(user);
        if (userId == null) return Results.Unauthorized();

        var frontendUrl = configuration.GetValue<string>("App:FrontendUrl") ?? "http://localhost:4200";
        var returnUrl = $"{frontendUrl}/billing";

        var result = await billingService.GetCustomerPortalUrlAsync(userId.Value, returnUrl);

        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 404);
    }

    private static async Task<IResult> GetSubscription(
        ClaimsPrincipal user,
        ISubscriptionService subscriptionService)
    {
        var userId = GetUserId(user);
        if (userId == null) return Results.Unauthorized();

        var result = await subscriptionService.GetUserSubscriptionAsync(userId.Value);

        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 404);
    }

    private static async Task<IResult> CheckAccess(
        ClaimsPrincipal user,
        ISubscriptionService subscriptionService)
    {
        var userId = GetUserId(user);
        if (userId == null) return Results.Unauthorized();

        var result = await subscriptionService.CheckAccessAsync(userId.Value);

        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 400);
    }

    private static async Task<IResult> HandleWebhook(
        string provider,
        HttpContext httpContext,
        IBillingService billingService)
    {
        using var reader = new StreamReader(httpContext.Request.Body);
        var payload = await reader.ReadToEndAsync();
        
        var signature = httpContext.Request.Headers["Stripe-Signature"].FirstOrDefault() 
                       ?? httpContext.Request.Headers["Paddle-Signature"].FirstOrDefault()
                       ?? httpContext.Request.Headers["X-Webhook-Signature"].FirstOrDefault()
                       ?? "";

        var result = await billingService.ProcessWebhookAsync(payload, signature);

        return result.IsSuccess
            ? Results.Ok(new { received = true })
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 400);
    }

    /// <summary>
    /// Mock checkout callback for testing - simulates successful checkout
    /// </summary>
    private static async Task<IResult> HandleMockCheckoutCallback(
        [FromQuery] string session_id,
        [FromQuery] Guid user_id,
        [FromQuery] string plan,
        [FromServices] WinningProductsHub.Infrastructure.Data.AppDbContext context,
        [FromServices] IAuditService auditService)
    {
        // Create a subscription for the user (mock flow)
        var now = DateTime.UtcNow;
        var durationMonths = plan.ToLower() switch
        {
            "quarterly" => 3,
            "biannual" => 6,
            "annual" => 12,
            _ => 1
        };

        var subscription = new WinningProductsHub.Domain.Entities.Subscription
        {
            UserId = user_id,
            Provider = WinningProductsHub.Domain.Enums.BillingProvider.Mock,
            ProviderCustomerId = $"mock_cust_{Guid.NewGuid():N}",
            ProviderSubscriptionId = $"mock_sub_{Guid.NewGuid():N}",
            PlanCode = plan.ToLower(),
            Status = WinningProductsHub.Domain.Enums.SubscriptionStatus.Active,
            CurrentPeriodStart = now,
            CurrentPeriodEnd = now.AddMonths(durationMonths)
        };

        context.Subscriptions.Add(subscription);
        await context.SaveChangesAsync();

        await auditService.LogAsync(user_id, "SUBSCRIPTION_CREATED", "Subscription", 
            subscription.Id.ToString(),
            new Dictionary<string, object>
            {
                { "planCode", plan },
                { "sessionId", session_id }
            });

        return Results.Ok(new 
        { 
            success = true, 
            message = "Mock subscription created successfully",
            subscription = new 
            {
                subscription.Id,
                subscription.PlanCode,
                subscription.Status,
                subscription.CurrentPeriodEnd
            }
        });
    }

    private static Guid? GetUserId(ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
