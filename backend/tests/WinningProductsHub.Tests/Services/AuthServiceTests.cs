using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using WinningProductsHub.Application.DTOs.Auth;
using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Domain.Entities;
using WinningProductsHub.Domain.Enums;
using WinningProductsHub.Infrastructure.Configuration;
using WinningProductsHub.Infrastructure.Data;
using WinningProductsHub.Infrastructure.Services;
using Xunit;

namespace WinningProductsHub.Tests.Services;

public class AuthServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly Mock<IEmailService> _emailServiceMock;
    private readonly Mock<IAuditService> _auditServiceMock;
    private readonly Mock<IOptions<JwtSettings>> _jwtSettingsMock;
    private readonly Mock<ILogger<AuthService>> _loggerMock;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        _context = new AppDbContext(options);
        _passwordHasherMock = new Mock<IPasswordHasher>();
        _tokenServiceMock = new Mock<ITokenService>();
        _emailServiceMock = new Mock<IEmailService>();
        _auditServiceMock = new Mock<IAuditService>();
        _loggerMock = new Mock<ILogger<AuthService>>();
        
        _jwtSettingsMock = new Mock<IOptions<JwtSettings>>();
        _jwtSettingsMock.Setup(x => x.Value).Returns(new JwtSettings
        {
            SecretKey = "test-secret-key-that-is-at-least-32-chars",
            Issuer = "test-issuer",
            Audience = "test-audience",
            AccessTokenExpirationMinutes = 15,
            RefreshTokenExpirationDays = 7
        });

        _authService = new AuthService(
            _context,
            _passwordHasherMock.Object,
            _tokenServiceMock.Object,
            _emailServiceMock.Object,
            _auditServiceMock.Object,
            _jwtSettingsMock.Object,
            _loggerMock.Object
        );

        // Seed user role
        _context.Roles.Add(new Role
        {
            Id = Guid.NewGuid(),
            Name = "User",
            Type = RoleType.User
        });
        _context.SaveChanges();
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    [Fact]
    public async Task RegisterAsync_ValidRequest_CreatesUserAndReturnsTokens()
    {
        // Arrange
        var request = new RegisterRequest("newuser@example.com", "Password123!", "John", "Doe");
        
        _passwordHasherMock.Setup(x => x.Hash(It.IsAny<string>())).Returns("hashed-password");
        _tokenServiceMock.Setup(x => x.GenerateEmailVerificationToken()).Returns("verification-token");
        _tokenServiceMock.Setup(x => x.GenerateAccessToken(It.IsAny<User>(), It.IsAny<IEnumerable<string>>()))
            .Returns("access-token");
        _tokenServiceMock.Setup(x => x.GenerateRefreshToken()).Returns("refresh-token");
        _emailServiceMock.Setup(x => x.SendEmailVerificationAsync(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.AccessToken.Should().Be("access-token");
        result.Data.RefreshToken.Should().Be("refresh-token");
        result.Data.User.Email.Should().Be("newuser@example.com");
        
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == "newuser@example.com");
        user.Should().NotBeNull();
        user!.FirstName.Should().Be("John");
        user.LastName.Should().Be("Doe");
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ReturnsError()
    {
        // Arrange
        var existingUser = new User
        {
            Email = "existing@example.com",
            PasswordHash = "hash"
        };
        _context.Users.Add(existingUser);
        await _context.SaveChangesAsync();

        var request = new RegisterRequest("existing@example.com", "Password123!", "John", "Doe");

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Email already registered");
        result.StatusCode.Should().Be(409);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsTokens()
    {
        // Arrange
        var userRole = await _context.Roles.FirstAsync(r => r.Type == RoleType.User);
        var user = new User
        {
            Email = "test@example.com",
            PasswordHash = "hashed-password",
            Status = UserStatus.Active
        };
        user.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = userRole.Id, Role = userRole });
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var request = new LoginRequest("test@example.com", "password");
        
        _passwordHasherMock.Setup(x => x.Verify("password", "hashed-password")).Returns(true);
        _tokenServiceMock.Setup(x => x.GenerateAccessToken(It.IsAny<User>(), It.IsAny<IEnumerable<string>>()))
            .Returns("access-token");
        _tokenServiceMock.Setup(x => x.GenerateRefreshToken()).Returns("refresh-token");

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.AccessToken.Should().Be("access-token");
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ReturnsError()
    {
        // Arrange
        var user = new User
        {
            Email = "test@example.com",
            PasswordHash = "hashed-password",
            Status = UserStatus.Active
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var request = new LoginRequest("test@example.com", "wrong-password");
        
        _passwordHasherMock.Setup(x => x.Verify("wrong-password", "hashed-password")).Returns(false);

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Invalid email or password");
        result.StatusCode.Should().Be(401);
    }

    [Fact]
    public async Task LoginAsync_SuspendedUser_ReturnsError()
    {
        // Arrange
        var user = new User
        {
            Email = "suspended@example.com",
            PasswordHash = "hashed-password",
            Status = UserStatus.Suspended
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var request = new LoginRequest("suspended@example.com", "password");
        
        _passwordHasherMock.Setup(x => x.Verify("password", "hashed-password")).Returns(true);

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Account is suspended");
        result.StatusCode.Should().Be(403);
    }

    [Fact]
    public async Task VerifyEmailAsync_ValidToken_ActivatesUser()
    {
        // Arrange
        var user = new User
        {
            Email = "test@example.com",
            PasswordHash = "hash",
            EmailVerificationToken = "valid-token",
            EmailVerificationTokenExpiry = DateTime.UtcNow.AddHours(1),
            Status = UserStatus.PendingVerification
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _emailServiceMock.Setup(x => x.SendWelcomeEmailAsync(It.IsAny<string>(), It.IsAny<string?>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _authService.VerifyEmailAsync("valid-token");

        // Assert
        result.IsSuccess.Should().BeTrue();
        
        var updatedUser = await _context.Users.FirstAsync(u => u.Id == user.Id);
        updatedUser.EmailVerified.Should().BeTrue();
        updatedUser.Status.Should().Be(UserStatus.Active);
        updatedUser.EmailVerificationToken.Should().BeNull();
    }

    [Fact]
    public async Task VerifyEmailAsync_ExpiredToken_ReturnsError()
    {
        // Arrange
        var user = new User
        {
            Email = "test@example.com",
            PasswordHash = "hash",
            EmailVerificationToken = "expired-token",
            EmailVerificationTokenExpiry = DateTime.UtcNow.AddHours(-1),
            Status = UserStatus.PendingVerification
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Act
        var result = await _authService.VerifyEmailAsync("expired-token");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Verification token has expired");
    }
}
