using WinningProductsHub.Domain.Entities;

namespace WinningProductsHub.Application.Interfaces;

public interface IBillingProvider
{
    Task<string> CreateCheckoutSessionAsync(User user, string planId);
    Task<string> GetCustomerPortalUrlAsync(string customerId);
}
