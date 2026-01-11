using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Infrastructure.Configuration;

namespace WinningProductsHub.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly AppSettings _appSettings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(
        IOptions<AppSettings> appSettings,
        ILogger<EmailService> logger)
    {
        _appSettings = appSettings.Value;
        _logger = logger;
    }

    public Task SendEmailVerificationAsync(string email, string token)
    {
        var verificationUrl = $"{_appSettings.FrontendUrl}/auth/verify-email?token={token}";
        
        // In production, integrate with an email provider (SendGrid, AWS SES, etc.)
        _logger.LogInformation(
            "📧 Email Verification for {Email}: {Url}",
            email,
            verificationUrl);

        return Task.CompletedTask;
    }

    public Task SendPasswordResetAsync(string email, string token)
    {
        var resetUrl = $"{_appSettings.FrontendUrl}/auth/reset-password?token={token}";
        
        _logger.LogInformation(
            "📧 Password Reset for {Email}: {Url}",
            email,
            resetUrl);

        return Task.CompletedTask;
    }

    public Task SendWelcomeEmailAsync(string email, string? firstName)
    {
        _logger.LogInformation(
            "📧 Welcome Email for {Email}: Hello {FirstName}, welcome to {AppName}!",
            email,
            firstName ?? "there",
            _appSettings.AppName);

        return Task.CompletedTask;
    }
}
