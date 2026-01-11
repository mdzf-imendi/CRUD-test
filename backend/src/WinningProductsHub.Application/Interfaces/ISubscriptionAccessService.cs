using WinningProductsHub.Domain.Entities;

namespace WinningProductsHub.Application.Interfaces;

public interface ISubscriptionAccessService
{
    Task<bool> HasPremiumAccessAsync(Guid userId);
}
