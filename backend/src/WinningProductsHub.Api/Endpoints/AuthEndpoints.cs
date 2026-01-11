using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WinningProductsHub.Application.DTOs.Auth;
using WinningProductsHub.Application.Interfaces;

namespace WinningProductsHub.Api.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth").WithTags("Authentication");

        group.MapPost("/register", Register)
            .WithName("Register")
            .WithDescription("Register a new user account")
            .Produces<AuthResponse>(201)
            .ProducesProblem(400)
            .ProducesProblem(409);

        group.MapPost("/login", Login)
            .WithName("Login")
            .WithDescription("Authenticate and receive tokens")
            .Produces<AuthResponse>()
            .ProducesProblem(401);

        group.MapPost("/refresh", RefreshToken)
            .WithName("RefreshToken")
            .WithDescription("Refresh access token using refresh token")
            .Produces<AuthResponse>()
            .ProducesProblem(401);

        group.MapPost("/logout", Logout)
            .WithName("Logout")
            .WithDescription("Invalidate refresh token")
            .RequireAuthorization()
            .Produces(204)
            .ProducesProblem(401);

        group.MapPost("/verify-email", VerifyEmail)
            .WithName("VerifyEmail")
            .WithDescription("Verify email address using token")
            .Produces(200)
            .ProducesProblem(400);

        group.MapPost("/forgot-password", ForgotPassword)
            .WithName("ForgotPassword")
            .WithDescription("Request password reset email")
            .Produces(200);

        group.MapPost("/reset-password", ResetPassword)
            .WithName("ResetPassword")
            .WithDescription("Reset password using token")
            .Produces(200)
            .ProducesProblem(400);
    }

    private static async Task<IResult> Register(
        [FromBody] RegisterRequest request,
        IAuthService authService,
        IValidator<RegisterRequest> validator)
    {
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var result = await authService.RegisterAsync(request);
        return result.IsSuccess
            ? Results.Created($"/me", result.Data)
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 400);
    }

    private static async Task<IResult> Login(
        [FromBody] LoginRequest request,
        IAuthService authService,
        IValidator<LoginRequest> validator)
    {
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var result = await authService.LoginAsync(request);
        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 401);
    }

    private static async Task<IResult> RefreshToken(
        [FromBody] RefreshTokenRequest request,
        IAuthService authService,
        IValidator<RefreshTokenRequest> validator)
    {
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var result = await authService.RefreshTokenAsync(request.RefreshToken);
        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 401);
    }

    private static async Task<IResult> Logout(
        ClaimsPrincipal user,
        IAuthService authService)
    {
        var userId = GetUserId(user);
        if (userId == null) return Results.Unauthorized();

        await authService.LogoutAsync(userId.Value);
        return Results.NoContent();
    }

    private static async Task<IResult> VerifyEmail(
        [FromBody] VerifyEmailRequest request,
        IAuthService authService)
    {
        var result = await authService.VerifyEmailAsync(request.Token);
        return result.IsSuccess
            ? Results.Ok(new { message = "Email verified successfully" })
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 400);
    }

    private static async Task<IResult> ForgotPassword(
        [FromBody] ForgotPasswordRequest request,
        IAuthService authService,
        IValidator<ForgotPasswordRequest> validator)
    {
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        await authService.ForgotPasswordAsync(request.Email);
        // Always return success to prevent email enumeration
        return Results.Ok(new { message = "If the email exists, a reset link has been sent" });
    }

    private static async Task<IResult> ResetPassword(
        [FromBody] ResetPasswordRequest request,
        IAuthService authService,
        IValidator<ResetPasswordRequest> validator)
    {
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var result = await authService.ResetPasswordAsync(request.Token, request.NewPassword);
        return result.IsSuccess
            ? Results.Ok(new { message = "Password reset successfully" })
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 400);
    }

    private static Guid? GetUserId(ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
