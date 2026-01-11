namespace WinningProductsHub.Application.Interfaces;

public interface IEmailService
{
    Task SendEmailVerificationAsync(string email, string token);
    Task SendPasswordResetAsync(string email, string token);
    Task SendWelcomeEmailAsync(string email, string? firstName);
}
