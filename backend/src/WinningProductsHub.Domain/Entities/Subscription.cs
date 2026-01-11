using WinningProductsHub.Domain.Common;
using WinningProductsHub.Domain.Enums;

namespace WinningProductsHub.Domain.Entities;

public class Subscription : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public BillingProvider Provider { get; set; }
    public string? ProviderCustomerId { get; set; }
    public string? ProviderSubscriptionId { get; set; }
    
    public string PlanCode { get; set; } = string.Empty;  // monthly, quarterly, biannual, annual
    public SubscriptionStatus Status { get; set; }
    
    public DateTime CurrentPeriodStart { get; set; }
    public DateTime CurrentPeriodEnd { get; set; }
    public bool CancelAtPeriodEnd { get; set; }
    public DateTime? CanceledAt { get; set; }
    
    // Trial support
    public bool IsTrialing { get; set; }
    public DateTime? TrialEnd { get; set; }
}
