using WinningProductsHub.Application.Common;
using WinningProductsHub.Application.DTOs.Auth;

namespace WinningProductsHub.Application.Interfaces;

public interface IAuthService
{
    Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request);
    Task<Result<AuthResponse>> LoginAsync(LoginRequest request);
    Task<Result<AuthResponse>> RefreshTokenAsync(string refreshToken);
    Task<Result> LogoutAsync(Guid userId);
    Task<Result> VerifyEmailAsync(string token);
    Task<Result> ForgotPasswordAsync(string email);
    Task<Result> ResetPasswordAsync(string token, string newPassword);
}
