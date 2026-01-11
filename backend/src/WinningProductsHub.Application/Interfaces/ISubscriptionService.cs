using WinningProductsHub.Application.Common;
using WinningProductsHub.Application.DTOs.Subscriptions;
using WinningProductsHub.Application.DTOs.Admin;

namespace WinningProductsHub.Application.Interfaces;

public interface ISubscriptionService
{
    Task<Result<SubscriptionDto>> GetUserSubscriptionAsync(Guid userId);
    Task<Result<SubscriptionAccessDto>> CheckAccessAsync(Guid userId);
    Task<Result<PagedResult<AdminSubscriptionDto>>> GetAllSubscriptionsAsync(PaginationParams pagination);
}
