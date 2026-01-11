namespace WinningProductsHub.Infrastructure.Configuration;

public class AppSettings
{
    public string AppName { get; set; } = "WinningProductsHub";
    public string FrontendUrl { get; set; } = "http://localhost:4200";
    public int RefundWindowDays { get; set; } = 14;
    public bool EnableFreeTrial { get; set; } = false;
    public int FreeTrialDays { get; set; } = 7;
}

public class SuperAdminSettings
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
