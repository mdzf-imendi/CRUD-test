using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Domain.Entities;

namespace WinningProductsHub.Infrastructure.Services.Billing;

public class MockBillingProvider : IBillingProvider
{
    public Task<string> CreateCheckoutSessionAsync(User user, string planId)
    {
        // Return a dummy URL that the frontend can redirect to
        // In a real app, this is Stripe/Paddle Checkout URL
        // For mock, we point to a frontend route that handles "success" simulation
        return Task.FromResult($"http://localhost:4200/billing/mock-checkout?plan={planId}&userId={user.Id}");
    }

    public Task<string> GetCustomerPortalUrlAsync(string customerId)
    {
        return Task.FromResult("http://localhost:4200/billing/mock-portal");
    }
}
