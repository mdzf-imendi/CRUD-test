using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using WinningProductsHub.Application.Common;
using WinningProductsHub.Application.DTOs.Admin;
using WinningProductsHub.Application.Interfaces;

namespace WinningProductsHub.Api.Endpoints;

public static class AdminEndpoints
{
    public static void MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/admin").WithTags("Admin").RequireAuthorization("Admin");

        // Dashboard
        group.MapGet("/dashboard", GetDashboardMetrics)
            .WithName("GetDashboardMetrics")
            .WithDescription("Get admin dashboard metrics")
            .Produces<DashboardMetricsDto>();

        // Users management
        group.MapGet("/users", GetUsers)
            .WithName("GetAdminUsers")
            .WithDescription("Get paginated list of users")
            .Produces<PagedResult<AdminUserDto>>();

        group.MapPatch("/users/{id:guid}/status", UpdateUserStatus)
            .WithName("UpdateUserStatus")
            .WithDescription("Update user status")
            .Produces(204)
            .ProducesProblem(400)
            .ProducesProblem(404);

        group.MapPatch("/users/{id:guid}/roles", UpdateUserRoles)
            .WithName("UpdateUserRoles")
            .WithDescription("Update user roles (SuperAdmin only)")
            .RequireAuthorization("SuperAdmin")
            .Produces(204)
            .ProducesProblem(400)
            .ProducesProblem(404);

        // Subscriptions
        group.MapGet("/subscriptions", GetSubscriptions)
            .WithName("GetAdminSubscriptions")
            .WithDescription("Get paginated list of subscriptions")
            .Produces<PagedResult<AdminSubscriptionDto>>();

        // Audit logs
        group.MapGet("/audit-logs", GetAuditLogs)
            .WithName("GetAuditLogs")
            .WithDescription("Get paginated audit logs")
            .Produces<PagedResult<AuditLogDto>>();
    }

    private static async Task<IResult> GetDashboardMetrics(IAdminService adminService)
    {
        var metrics = await adminService.GetDashboardMetricsAsync();
        return Results.Ok(metrics);
    }

    private static async Task<IResult> GetUsers(
        [AsParameters] PaginationParams pagination,
        [FromQuery] string? search,
        IUserService userService)
    {
        var result = await userService.GetAllUsersAsync(pagination, search);
        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 400);
    }

    private static async Task<IResult> UpdateUserStatus(
        Guid id,
        [FromBody] UpdateUserStatusRequest request,
        ClaimsPrincipal user,
        IUserService userService)
    {
        var actorId = GetUserId(user);
        if (actorId == null) return Results.Unauthorized();

        var result = await userService.UpdateUserStatusAsync(id, request.Status, actorId.Value);
        return result.IsSuccess
            ? Results.NoContent()
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 400);
    }

    private static async Task<IResult> UpdateUserRoles(
        Guid id,
        [FromBody] UpdateUserRolesRequest request,
        ClaimsPrincipal user,
        IUserService userService)
    {
        var actorId = GetUserId(user);
        if (actorId == null) return Results.Unauthorized();

        var result = await userService.UpdateUserRolesAsync(id, request.Roles, actorId.Value);
        return result.IsSuccess
            ? Results.NoContent()
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 400);
    }

    private static async Task<IResult> GetSubscriptions(
        [AsParameters] PaginationParams pagination,
        ISubscriptionService subscriptionService)
    {
        var result = await subscriptionService.GetAllSubscriptionsAsync(pagination);
        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 400);
    }

    private static async Task<IResult> GetAuditLogs(
        [AsParameters] PaginationParams pagination,
        [AsParameters] AuditLogFilterParams filters,
        IAuditService auditService)
    {
        var result = await auditService.GetLogsAsync(filters, pagination);
        return Results.Ok(result);
    }

    private static Guid? GetUserId(ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
