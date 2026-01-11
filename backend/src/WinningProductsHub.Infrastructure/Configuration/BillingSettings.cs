namespace WinningProductsHub.Infrastructure.Configuration;

public class BillingSettings
{
    public string Provider { get; set; } = "Mock"; // Mock, Stripe, Paddle
    public StripeSettings Stripe { get; set; } = new();
    public PaddleSettings Paddle { get; set; } = new();
}

public class StripeSettings
{
    public string SecretKey { get; set; } = string.Empty;
    public string PublishableKey { get; set; } = string.Empty;
    public string WebhookSecret { get; set; } = string.Empty;
    public Dictionary<string, string> PriceIds { get; set; } = new();
}

public class PaddleSettings
{
    public string VendorId { get; set; } = string.Empty;
    public string VendorAuthCode { get; set; } = string.Empty;
    public string PublicKey { get; set; } = string.Empty;
    public string WebhookSecret { get; set; } = string.Empty;
    public bool UseSandbox { get; set; } = true;
    public Dictionary<string, string> PriceIds { get; set; } = new();
}
