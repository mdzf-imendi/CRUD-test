using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Domain.Entities;
using WinningProductsHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace WinningProductsHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BillingController : ControllerBase
{
    private readonly IBillingProvider _billingProvider;
    private readonly AppDbContext _context;

    public BillingController(IBillingProvider billingProvider, AppDbContext context)
    {
        _billingProvider = billingProvider;
        _context = context;
    }

    [HttpGet("plans")]
    public IActionResult GetPlans()
    {
        var plans = new[]
        {
            new { Id = "monthly", Name = "Monthly", Price = 29.00, Interval = "month" },
            new { Id = "quarterly", Name = "Quarterly", Price = 79.00, Interval = "3 months" },
            new { Id = "biannual", Name = "6 Months", Price = 149.00, Interval = "6 months" },
            new { Id = "yearly", Name = "Yearly", Price = 249.00, Interval = "year" }
        };
        return Ok(plans);
    }

    [HttpPost("checkout")]
    [Authorize]
    public async Task<IActionResult> CreateCheckout([FromBody] CreateCheckoutRequest request)
    {
        var idClaim = User.FindFirst("id");
        if (idClaim == null) return Unauthorized();
        
        var userId = Guid.Parse(idClaim.Value);
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return NotFound();

        var url = await _billingProvider.CreateCheckoutSessionAsync(user, request.PlanId);
        return Ok(new { Url = url });
    }

    [HttpPost("webhooks/mock")]
    public async Task<IActionResult> MockWebhook([FromBody] MockWebhookRequest request)
    {
        // Simulate a successful subscription
        var user = await _context.Users.FindAsync(request.UserId);
        if (user == null) return NotFound("User not found");

        var sub = await _context.Subscriptions.FirstOrDefaultAsync(s => s.UserId == request.UserId);
        if (sub == null)
        {
            sub = new Subscription
            {
                UserId = request.UserId,
                Provider = "mock",
                ProviderCustomerId = "mock_cust_" + request.UserId,
                ProviderSubscriptionId = "mock_sub_" + Guid.NewGuid(),
                PlanCode = request.PlanId,
                Status = "active",
                CurrentPeriodStart = DateTime.UtcNow,
                CurrentPeriodEnd = DateTime.UtcNow.AddMonths(1),
                CancelAtPeriodEnd = false
            };
            _context.Subscriptions.Add(sub);
        }
        else
        {
            sub.Status = "active";
            sub.CurrentPeriodEnd = DateTime.UtcNow.AddMonths(1);
            sub.PlanCode = request.PlanId;
        }

        await _context.SaveChangesAsync();
        return Ok("Processed");
    }
}

public record CreateCheckoutRequest(string PlanId);
public record MockWebhookRequest(Guid UserId, string PlanId);
