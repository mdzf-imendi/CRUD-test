using System;

namespace WinningProductsHub.Domain.Entities;

public class Subscription : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public string Provider { get; set; } = string.Empty; // "paddle", "stripe"
    public string ProviderCustomerId { get; set; } = string.Empty;
    public string ProviderSubscriptionId { get; set; } = string.Empty;
    
    public string PlanCode { get; set; } = string.Empty; // e.g. "monthly", "yearly"
    public string Status { get; set; } = "inactive"; // active, trialing, past_due, canceled, inactive
    
    public DateTime CurrentPeriodStart { get; set; }
    public DateTime CurrentPeriodEnd { get; set; }
    public bool CancelAtPeriodEnd { get; set; }
}
