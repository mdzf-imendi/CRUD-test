using Microsoft.EntityFrameworkCore;
using WinningProductsHub.Application.Common;
using WinningProductsHub.Application.DTOs.Admin;
using WinningProductsHub.Application.DTOs.Subscriptions;
using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Domain.Enums;
using WinningProductsHub.Infrastructure.Data;

namespace WinningProductsHub.Infrastructure.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly AppDbContext _context;
    private readonly ISubscriptionAccessService _accessService;

    public SubscriptionService(AppDbContext context, ISubscriptionAccessService accessService)
    {
        _context = context;
        _accessService = accessService;
    }

    public async Task<Result<SubscriptionDto>> GetUserSubscriptionAsync(Guid userId)
    {
        var subscription = await _context.Subscriptions
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CurrentPeriodEnd)
            .FirstOrDefaultAsync();

        if (subscription == null)
        {
            return Result<SubscriptionDto>.Failure("No subscription found", 404);
        }

        return Result<SubscriptionDto>.Success(new SubscriptionDto(
            subscription.Id,
            subscription.PlanCode,
            subscription.Status.ToString(),
            subscription.Provider.ToString(),
            subscription.CurrentPeriodStart,
            subscription.CurrentPeriodEnd,
            subscription.CancelAtPeriodEnd,
            subscription.CanceledAt,
            subscription.IsTrialing,
            subscription.TrialEnd,
            subscription.CreatedAt
        ));
    }

    public async Task<Result<SubscriptionAccessDto>> CheckAccessAsync(Guid userId)
    {
        var (hasAccess, reason, expiresAt) = await _accessService.GetAccessDetailsAsync(userId);
        return Result<SubscriptionAccessDto>.Success(new SubscriptionAccessDto(hasAccess, reason, expiresAt));
    }

    public async Task<Result<PagedResult<AdminSubscriptionDto>>> GetAllSubscriptionsAsync(PaginationParams pagination)
    {
        var query = _context.Subscriptions
            .Include(s => s.User)
            .AsQueryable();

        var totalCount = await query.CountAsync();

        var subscriptions = await query
            .OrderByDescending(s => s.CreatedAt)
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(s => new AdminSubscriptionDto(
                s.Id,
                s.UserId,
                s.User.Email,
                s.PlanCode,
                s.Status.ToString(),
                s.Provider.ToString(),
                s.CurrentPeriodStart,
                s.CurrentPeriodEnd,
                s.CancelAtPeriodEnd,
                s.CreatedAt
            ))
            .ToListAsync();

        return Result<PagedResult<AdminSubscriptionDto>>.Success(new PagedResult<AdminSubscriptionDto>
        {
            Items = subscriptions,
            Page = pagination.Page,
            PageSize = pagination.PageSize,
            TotalCount = totalCount
        });
    }
}
