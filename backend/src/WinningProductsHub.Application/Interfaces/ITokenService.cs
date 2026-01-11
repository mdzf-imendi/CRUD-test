using WinningProductsHub.Domain.Entities;

namespace WinningProductsHub.Application.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user, IEnumerable<string> roles);
    string GenerateRefreshToken();
    string GenerateEmailVerificationToken();
    string GeneratePasswordResetToken();
    (bool IsValid, Guid? UserId, IEnumerable<string>? Roles) ValidateAccessToken(string token);
}
