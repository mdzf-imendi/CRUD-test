using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WinningProductsHub.Application.DTOs.Auth;
using WinningProductsHub.Application.Interfaces;

namespace WinningProductsHub.Api.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/me").WithTags("User Profile").RequireAuthorization();

        group.MapGet("/", GetProfile)
            .WithName("GetProfile")
            .WithDescription("Get current user profile")
            .Produces<UserDto>()
            .ProducesProblem(401);

        group.MapPatch("/", UpdateProfile)
            .WithName("UpdateProfile")
            .WithDescription("Update current user profile")
            .Produces<UserDto>()
            .ProducesProblem(400)
            .ProducesProblem(401);
    }

    private static async Task<IResult> GetProfile(
        ClaimsPrincipal user,
        IUserService userService)
    {
        var userId = GetUserId(user);
        if (userId == null) return Results.Unauthorized();

        var result = await userService.GetByIdAsync(userId.Value);
        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 404);
    }

    private static async Task<IResult> UpdateProfile(
        ClaimsPrincipal user,
        [FromBody] UpdateProfileRequest request,
        IUserService userService,
        IValidator<UpdateProfileRequest> validator)
    {
        var userId = GetUserId(user);
        if (userId == null) return Results.Unauthorized();

        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var result = await userService.UpdateProfileAsync(userId.Value, request);
        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 400);
    }

    private static Guid? GetUserId(ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
