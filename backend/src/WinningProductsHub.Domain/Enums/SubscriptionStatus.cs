namespace WinningProductsHub.Domain.Enums;

public enum SubscriptionStatus
{
    Active = 1,
    Trialing = 2,
    PastDue = 3,
    Canceled = 4,
    Unpaid = 5,
    Incomplete = 6,
    IncompleteExpired = 7,
    Paused = 8
}
