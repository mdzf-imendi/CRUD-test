namespace WinningProductsHub.Application.DTOs.Subscriptions;

public record SubscriptionDto(
    Guid Id,
    string PlanCode,
    string Status,
    string Provider,
    DateTime CurrentPeriodStart,
    DateTime CurrentPeriodEnd,
    bool CancelAtPeriodEnd,
    DateTime? CanceledAt,
    bool IsTrialing,
    DateTime? TrialEnd,
    DateTime CreatedAt
);

public record PlanDto(
    string Code,
    string Name,
    string Description,
    decimal Price,
    string Currency,
    int DurationMonths,
    decimal? DiscountPercent
);

public record CheckoutSessionRequest(string PlanCode);

public record CheckoutSessionResponse(
    string CheckoutUrl,
    string SessionId
);

public record PortalResponse(string PortalUrl);

public record SubscriptionAccessDto(
    bool HasAccess,
    string? Reason,
    DateTime? ExpiresAt
);
