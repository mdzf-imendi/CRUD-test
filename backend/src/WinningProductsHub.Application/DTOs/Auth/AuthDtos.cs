namespace WinningProductsHub.Application.DTOs.Auth;

public record RegisterRequest(
    string Email,
    string Password,
    string? FirstName,
    string? LastName
);

public record LoginRequest(
    string Email,
    string Password
);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    UserDto User
);

public record RefreshTokenRequest(string RefreshToken);

public record VerifyEmailRequest(string Token);

public record ForgotPasswordRequest(string Email);

public record ResetPasswordRequest(
    string Token,
    string NewPassword
);

public record UserDto(
    Guid Id,
    string Email,
    string? FirstName,
    string? LastName,
    bool EmailVerified,
    string Status,
    IEnumerable<string> Roles,
    DateTime CreatedAt
);

public record UpdateProfileRequest(
    string? FirstName,
    string? LastName
);
