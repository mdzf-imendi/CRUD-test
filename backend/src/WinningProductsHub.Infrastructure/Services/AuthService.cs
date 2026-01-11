using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WinningProductsHub.Application.Common;
using WinningProductsHub.Application.DTOs.Auth;
using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Domain.Entities;
using WinningProductsHub.Domain.Enums;
using WinningProductsHub.Infrastructure.Configuration;
using WinningProductsHub.Infrastructure.Data;

namespace WinningProductsHub.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly IAuditService _auditService;
    private readonly JwtSettings _jwtSettings;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        AppDbContext context,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IEmailService emailService,
        IAuditService auditService,
        IOptions<JwtSettings> jwtSettings,
        ILogger<AuthService> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _emailService = emailService;
        _auditService = auditService;
        _jwtSettings = jwtSettings.Value;
        _logger = logger;
    }

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

        if (existingUser != null)
        {
            return Result<AuthResponse>.Failure("Email already registered", 409);
        }

        var userRole = await _context.Roles.FirstOrDefaultAsync(r => r.Type == RoleType.User);
        if (userRole == null)
        {
            _logger.LogError("User role not found in database");
            return Result<AuthResponse>.Failure("System configuration error", 500);
        }

        var user = new User
        {
            Email = request.Email.ToLowerInvariant(),
            PasswordHash = _passwordHasher.Hash(request.Password),
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmailVerified = false,
            Status = UserStatus.PendingVerification,
            EmailVerificationToken = _tokenService.GenerateEmailVerificationToken(),
            EmailVerificationTokenExpiry = DateTime.UtcNow.AddHours(24)
        };

        user.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = userRole.Id });

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Send verification email
        await _emailService.SendEmailVerificationAsync(user.Email, user.EmailVerificationToken);

        await _auditService.LogAsync(user.Id, "USER_REGISTERED", "User", user.Id.ToString());

        var roles = new[] { userRole.Name };
        var accessToken = _tokenService.GenerateAccessToken(user, roles);
        var refreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
        await _context.SaveChangesAsync();

        return Result<AuthResponse>.Success(new AuthResponse(
            accessToken,
            refreshToken,
            DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            MapToUserDto(user, roles)
        ));
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

        if (user == null)
        {
            return Result<AuthResponse>.Failure("Invalid email or password", 401);
        }

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            await _auditService.LogAsync(null, "LOGIN_FAILED", "User", user.Id.ToString(),
                new Dictionary<string, object> { { "reason", "invalid_password" } });
            return Result<AuthResponse>.Failure("Invalid email or password", 401);
        }

        if (user.Status == UserStatus.Suspended)
        {
            return Result<AuthResponse>.Failure("Account is suspended", 403);
        }

        if (user.Status == UserStatus.Inactive)
        {
            return Result<AuthResponse>.Failure("Account is inactive", 403);
        }

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        var accessToken = _tokenService.GenerateAccessToken(user, roles);
        var refreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(user.Id, "USER_LOGIN", "User", user.Id.ToString());

        return Result<AuthResponse>.Success(new AuthResponse(
            accessToken,
            refreshToken,
            DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            MapToUserDto(user, roles)
        ));
    }

    public async Task<Result<AuthResponse>> RefreshTokenAsync(string refreshToken)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);

        if (user == null || user.RefreshTokenExpiry < DateTime.UtcNow)
        {
            return Result<AuthResponse>.Failure("Invalid or expired refresh token", 401);
        }

        if (user.Status != UserStatus.Active && user.Status != UserStatus.PendingVerification)
        {
            return Result<AuthResponse>.Failure("Account is not active", 403);
        }

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        var newAccessToken = _tokenService.GenerateAccessToken(user, roles);
        var newRefreshToken = _tokenService.GenerateRefreshToken();

        // Rotate refresh token
        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);
        await _context.SaveChangesAsync();

        return Result<AuthResponse>.Success(new AuthResponse(
            newAccessToken,
            newRefreshToken,
            DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            MapToUserDto(user, roles)
        ));
    }

    public async Task<Result> LogoutAsync(Guid userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            return Result.Failure("User not found", 404);
        }

        user.RefreshToken = null;
        user.RefreshTokenExpiry = null;
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(userId, "USER_LOGOUT", "User", userId.ToString());

        return Result.Success();
    }

    public async Task<Result> VerifyEmailAsync(string token)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.EmailVerificationToken == token);

        if (user == null)
        {
            return Result.Failure("Invalid verification token", 400);
        }

        if (user.EmailVerificationTokenExpiry < DateTime.UtcNow)
        {
            return Result.Failure("Verification token has expired", 400);
        }

        user.EmailVerified = true;
        user.EmailVerificationToken = null;
        user.EmailVerificationTokenExpiry = null;
        user.Status = UserStatus.Active;
        await _context.SaveChangesAsync();

        await _emailService.SendWelcomeEmailAsync(user.Email, user.FirstName);
        await _auditService.LogAsync(user.Id, "EMAIL_VERIFIED", "User", user.Id.ToString());

        return Result.Success();
    }

    public async Task<Result> ForgotPasswordAsync(string email)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());

        // Always return success to prevent email enumeration
        if (user == null)
        {
            return Result.Success();
        }

        user.PasswordResetToken = _tokenService.GeneratePasswordResetToken();
        user.PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(1);
        await _context.SaveChangesAsync();

        await _emailService.SendPasswordResetAsync(user.Email, user.PasswordResetToken);
        await _auditService.LogAsync(user.Id, "PASSWORD_RESET_REQUESTED", "User", user.Id.ToString());

        return Result.Success();
    }

    public async Task<Result> ResetPasswordAsync(string token, string newPassword)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.PasswordResetToken == token);

        if (user == null)
        {
            return Result.Failure("Invalid reset token", 400);
        }

        if (user.PasswordResetTokenExpiry < DateTime.UtcNow)
        {
            return Result.Failure("Reset token has expired", 400);
        }

        user.PasswordHash = _passwordHasher.Hash(newPassword);
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiry = null;
        user.RefreshToken = null; // Invalidate existing sessions
        user.RefreshTokenExpiry = null;
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(user.Id, "PASSWORD_RESET_COMPLETED", "User", user.Id.ToString());

        return Result.Success();
    }

    private static UserDto MapToUserDto(User user, IEnumerable<string> roles)
    {
        return new UserDto(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.EmailVerified,
            user.Status.ToString(),
            roles,
            user.CreatedAt
        );
    }
}
