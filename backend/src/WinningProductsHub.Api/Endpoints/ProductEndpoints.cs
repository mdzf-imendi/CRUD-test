using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WinningProductsHub.Application.Common;
using WinningProductsHub.Application.DTOs.Products;
using WinningProductsHub.Application.Interfaces;

namespace WinningProductsHub.Api.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/products").WithTags("Products");

        // Public endpoints (with optional auth for enhanced experience)
        group.MapGet("/", GetProducts)
            .WithName("GetProducts")
            .WithDescription("Get paginated list of products (premium fields require subscription)")
            .Produces<PagedResult<ProductDto>>();

        group.MapGet("/{id:guid}", GetProductById)
            .WithName("GetProductById")
            .WithDescription("Get product details (premium fields require subscription)")
            .Produces<ProductDto>()
            .ProducesProblem(404);

        // Authenticated endpoints
        group.MapPost("/{id:guid}/favorite", AddFavorite)
            .WithName("AddFavorite")
            .WithDescription("Add product to favorites")
            .RequireAuthorization()
            .Produces(204)
            .ProducesProblem(404);

        group.MapDelete("/{id:guid}/favorite", RemoveFavorite)
            .WithName("RemoveFavorite")
            .WithDescription("Remove product from favorites")
            .RequireAuthorization()
            .Produces(204);

        group.MapGet("/{id:guid}/note", GetProductNote)
            .WithName("GetProductNote")
            .WithDescription("Get user's note for a product")
            .RequireAuthorization()
            .Produces<ProductNoteDto>()
            .ProducesProblem(404);

        group.MapPut("/{id:guid}/note", UpdateProductNote)
            .WithName("UpdateProductNote")
            .WithDescription("Update user's note for a product")
            .RequireAuthorization()
            .Produces<ProductNoteDto>()
            .ProducesProblem(400);

        // Favorites list
        app.MapGet("/me/favorites", GetUserFavorites)
            .WithTags("User Profile")
            .WithName("GetUserFavorites")
            .WithDescription("Get user's favorite products")
            .RequireAuthorization()
            .Produces<PagedResult<ProductDto>>();

        // Admin endpoints
        group.MapPost("/", CreateProduct)
            .WithName("CreateProduct")
            .WithDescription("Create a new product (Admin only)")
            .RequireAuthorization("Admin")
            .Produces<ProductDto>(201)
            .ProducesProblem(400);

        group.MapPut("/{id:guid}", UpdateProduct)
            .WithName("UpdateProduct")
            .WithDescription("Update a product (Admin only)")
            .RequireAuthorization("Admin")
            .Produces<ProductDto>()
            .ProducesProblem(400)
            .ProducesProblem(404);

        group.MapDelete("/{id:guid}", DeleteProduct)
            .WithName("DeleteProduct")
            .WithDescription("Delete a product (Admin only)")
            .RequireAuthorization("Admin")
            .Produces(204)
            .ProducesProblem(404);
    }

    private static async Task<IResult> GetProducts(
        [AsParameters] ProductFilterParams filters,
        [AsParameters] PaginationParams pagination,
        ClaimsPrincipal user,
        IProductService productService,
        ISubscriptionAccessService accessService)
    {
        var userId = GetUserId(user);
        var hasPremiumAccess = userId.HasValue && await accessService.HasPremiumAccessAsync(userId.Value);

        if (hasPremiumAccess)
        {
            var result = await productService.GetProductsAsync(filters, pagination, userId);
            return result.IsSuccess ? Results.Ok(result.Data) : Results.Problem(result.Error);
        }
        else
        {
            // Return preview for non-subscribers
            var result = await productService.GetProductsPreviewAsync(filters, pagination);
            return result.IsSuccess ? Results.Ok(result.Data) : Results.Problem(result.Error);
        }
    }

    private static async Task<IResult> GetProductById(
        Guid id,
        ClaimsPrincipal user,
        IProductService productService,
        ISubscriptionAccessService accessService)
    {
        var userId = GetUserId(user);
        var hasPremiumAccess = userId.HasValue && await accessService.HasPremiumAccessAsync(userId.Value);

        var result = await productService.GetProductByIdAsync(id, userId, hasPremiumAccess);
        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 404);
    }

    private static async Task<IResult> AddFavorite(
        Guid id,
        ClaimsPrincipal user,
        IProductService productService)
    {
        var userId = GetUserId(user);
        if (userId == null) return Results.Unauthorized();

        var result = await productService.AddFavoriteAsync(id, userId.Value);
        return result.IsSuccess
            ? Results.NoContent()
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 400);
    }

    private static async Task<IResult> RemoveFavorite(
        Guid id,
        ClaimsPrincipal user,
        IProductService productService)
    {
        var userId = GetUserId(user);
        if (userId == null) return Results.Unauthorized();

        var result = await productService.RemoveFavoriteAsync(id, userId.Value);
        return result.IsSuccess
            ? Results.NoContent()
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 400);
    }

    private static async Task<IResult> GetProductNote(
        Guid id,
        ClaimsPrincipal user,
        IProductService productService)
    {
        var userId = GetUserId(user);
        if (userId == null) return Results.Unauthorized();

        var result = await productService.GetProductNoteAsync(id, userId.Value);
        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 404);
    }

    private static async Task<IResult> UpdateProductNote(
        Guid id,
        [FromBody] UpdateProductNoteRequest request,
        ClaimsPrincipal user,
        IProductService productService,
        IValidator<UpdateProductNoteRequest> validator)
    {
        var userId = GetUserId(user);
        if (userId == null) return Results.Unauthorized();

        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var result = await productService.UpdateProductNoteAsync(id, userId.Value, request.Note);
        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 400);
    }

    private static async Task<IResult> GetUserFavorites(
        [AsParameters] PaginationParams pagination,
        ClaimsPrincipal user,
        IProductService productService)
    {
        var userId = GetUserId(user);
        if (userId == null) return Results.Unauthorized();

        var result = await productService.GetUserFavoritesAsync(userId.Value, pagination);
        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 400);
    }

    private static async Task<IResult> CreateProduct(
        [FromBody] CreateProductRequest request,
        ClaimsPrincipal user,
        IProductService productService,
        IValidator<CreateProductRequest> validator)
    {
        var userId = GetUserId(user);
        if (userId == null) return Results.Unauthorized();

        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var result = await productService.CreateProductAsync(request, userId.Value);
        return result.IsSuccess
            ? Results.Created($"/products/{result.Data!.Id}", result.Data)
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 400);
    }

    private static async Task<IResult> UpdateProduct(
        Guid id,
        [FromBody] UpdateProductRequest request,
        ClaimsPrincipal user,
        IProductService productService,
        IValidator<UpdateProductRequest> validator)
    {
        var userId = GetUserId(user);
        if (userId == null) return Results.Unauthorized();

        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        var result = await productService.UpdateProductAsync(id, request, userId.Value);
        return result.IsSuccess
            ? Results.Ok(result.Data)
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 400);
    }

    private static async Task<IResult> DeleteProduct(
        Guid id,
        ClaimsPrincipal user,
        IProductService productService)
    {
        var userId = GetUserId(user);
        if (userId == null) return Results.Unauthorized();

        var result = await productService.DeleteProductAsync(id, userId.Value);
        return result.IsSuccess
            ? Results.NoContent()
            : Results.Problem(result.Error, statusCode: result.StatusCode ?? 404);
    }

    private static Guid? GetUserId(ClaimsPrincipal user)
    {
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
