using WinningProductsHub.Application.Common;
using WinningProductsHub.Application.DTOs.Subscriptions;

namespace WinningProductsHub.Application.Interfaces;

public interface IBillingService
{
    Task<IEnumerable<PlanDto>> GetPlansAsync();
    Task<Result<CheckoutSessionResponse>> CreateCheckoutSessionAsync(Guid userId, string planCode, string successUrl, string cancelUrl);
    Task<Result<PortalResponse>> GetCustomerPortalUrlAsync(Guid userId, string returnUrl);
    Task<Result> ProcessWebhookAsync(string payload, string signature);
}
