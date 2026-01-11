using WinningProductsHub.Application.Common;
using WinningProductsHub.Application.DTOs.Products;

namespace WinningProductsHub.Application.Interfaces;

public interface IProductService
{
    Task<Result<PagedResult<ProductPreviewDto>>> GetProductsPreviewAsync(
        ProductFilterParams filters, 
        PaginationParams pagination);
    
    Task<Result<PagedResult<ProductDto>>> GetProductsAsync(
        ProductFilterParams filters, 
        PaginationParams pagination,
        Guid? userId = null);
    
    Task<Result<ProductDto>> GetProductByIdAsync(Guid id, Guid? userId = null, bool hasPremiumAccess = false);
    
    Task<Result<ProductDto>> CreateProductAsync(CreateProductRequest request, Guid createdById);
    
    Task<Result<ProductDto>> UpdateProductAsync(Guid id, UpdateProductRequest request, Guid updatedById);
    
    Task<Result> DeleteProductAsync(Guid id, Guid deletedById);
    
    // Favorites
    Task<Result> AddFavoriteAsync(Guid productId, Guid userId);
    Task<Result> RemoveFavoriteAsync(Guid productId, Guid userId);
    Task<Result<PagedResult<ProductDto>>> GetUserFavoritesAsync(Guid userId, PaginationParams pagination);
    
    // Notes
    Task<Result<ProductNoteDto>> GetProductNoteAsync(Guid productId, Guid userId);
    Task<Result<ProductNoteDto>> UpdateProductNoteAsync(Guid productId, Guid userId, string note);
}
