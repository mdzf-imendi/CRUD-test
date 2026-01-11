namespace WinningProductsHub.Application.DTOs.Admin;

public record DashboardMetricsDto(
    int TotalUsers,
    int ActiveSubscribers,
    decimal Mrr,
    int ProductCount,
    int NewUsersThisMonth,
    int NewSubscribersThisMonth
);

public record AdminUserDto(
    Guid Id,
    string Email,
    string? FirstName,
    string? LastName,
    bool EmailVerified,
    string Status,
    IEnumerable<string> Roles,
    DateTime CreatedAt,
    SubscriptionSummaryDto? ActiveSubscription
);

public record SubscriptionSummaryDto(
    string PlanCode,
    string Status,
    DateTime CurrentPeriodEnd,
    bool CancelAtPeriodEnd
);

public record UpdateUserStatusRequest(string Status);

public record UpdateUserRolesRequest(List<string> Roles);

public record AdminSubscriptionDto(
    Guid Id,
    Guid UserId,
    string UserEmail,
    string PlanCode,
    string Status,
    string Provider,
    DateTime CurrentPeriodStart,
    DateTime CurrentPeriodEnd,
    bool CancelAtPeriodEnd,
    DateTime CreatedAt
);

public record AuditLogDto(
    Guid Id,
    Guid? ActorUserId,
    string? ActorEmail,
    string Action,
    string? EntityType,
    string? EntityId,
    Dictionary<string, object>? Metadata,
    string? IpAddress,
    DateTime CreatedAt
);

public record AuditLogFilterParams(
    string? Action,
    string? EntityType,
    Guid? ActorUserId,
    DateTime? FromDate,
    DateTime? ToDate
);
