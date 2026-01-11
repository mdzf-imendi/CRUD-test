using Microsoft.EntityFrameworkCore;
using WinningProductsHub.Application.Common;
using WinningProductsHub.Application.DTOs.Products;
using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Domain.Entities;
using WinningProductsHub.Infrastructure.Data;

namespace WinningProductsHub.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;
    private readonly IAuditService _auditService;

    public ProductService(AppDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<Result<PagedResult<ProductPreviewDto>>> GetProductsPreviewAsync(
        ProductFilterParams filters,
        PaginationParams pagination)
    {
        var query = _context.Products
            .Where(p => p.IsPublished)
            .AsQueryable();

        query = ApplyFilters(query, filters);

        var totalCount = await query.CountAsync();

        query = ApplySorting(query, filters.SortBy, filters.SortDescending);

        var items = await query
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(p => new ProductPreviewDto(
                p.Id,
                p.Title,
                p.Category,
                p.Tags,
                p.Platform,
                p.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).FirstOrDefault(),
                p.CreatedAt
            ))
            .ToListAsync();

        return Result<PagedResult<ProductPreviewDto>>.Success(new PagedResult<ProductPreviewDto>
        {
            Items = items,
            Page = pagination.Page,
            PageSize = pagination.PageSize,
            TotalCount = totalCount
        });
    }

    public async Task<Result<PagedResult<ProductDto>>> GetProductsAsync(
        ProductFilterParams filters,
        PaginationParams pagination,
        Guid? userId = null)
    {
        var query = _context.Products
            .Include(p => p.Images)
            .Where(p => p.IsPublished)
            .AsQueryable();

        query = ApplyFilters(query, filters);

        var totalCount = await query.CountAsync();

        query = ApplySorting(query, filters.SortBy, filters.SortDescending);

        var products = await query
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        var productIds = products.Select(p => p.Id).ToList();

        var userFavorites = userId.HasValue
            ? await _context.Favorites
                .Where(f => f.UserId == userId.Value && productIds.Contains(f.ProductId))
                .Select(f => f.ProductId)
                .ToListAsync()
            : new List<Guid>();

        var userNotes = userId.HasValue
            ? await _context.ProductNotes
                .Where(n => n.UserId == userId.Value && productIds.Contains(n.ProductId))
                .ToDictionaryAsync(n => n.ProductId, n => n.Note)
            : new Dictionary<Guid, string>();

        var items = products.Select(p => MapToProductDto(p, 
            userFavorites.Contains(p.Id), 
            userNotes.GetValueOrDefault(p.Id))).ToList();

        return Result<PagedResult<ProductDto>>.Success(new PagedResult<ProductDto>
        {
            Items = items,
            Page = pagination.Page,
            PageSize = pagination.PageSize,
            TotalCount = totalCount
        });
    }

    public async Task<Result<ProductDto>> GetProductByIdAsync(Guid id, Guid? userId = null, bool hasPremiumAccess = false)
    {
        var product = await _context.Products
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return Result<ProductDto>.Failure("Product not found", 404);
        }

        if (!product.IsPublished && !hasPremiumAccess)
        {
            return Result<ProductDto>.Failure("Product not found", 404);
        }

        var isFavorite = userId.HasValue && await _context.Favorites
            .AnyAsync(f => f.UserId == userId.Value && f.ProductId == id);

        var userNote = userId.HasValue
            ? await _context.ProductNotes
                .Where(n => n.UserId == userId.Value && n.ProductId == id)
                .Select(n => n.Note)
                .FirstOrDefaultAsync()
            : null;

        var dto = MapToProductDto(product, isFavorite, userNote, !hasPremiumAccess);
        return Result<ProductDto>.Success(dto);
    }

    public async Task<Result<ProductDto>> CreateProductAsync(CreateProductRequest request, Guid createdById)
    {
        var product = new Product
        {
            Title = request.Title,
            Description = request.Description,
            Category = request.Category,
            Tags = request.Tags ?? new List<string>(),
            Markets = request.Markets ?? new List<string>(),
            Platform = request.Platform,
            ScoreDemand = request.ScoreDemand,
            ScoreCompetition = request.ScoreCompetition,
            ScoreMargin = request.ScoreMargin,
            PriceMin = request.PriceMin,
            PriceMax = request.PriceMax,
            SupplierUrl = request.SupplierUrl,
            SourceUrl = request.SourceUrl,
            IsPublished = request.IsPublished,
            CreatedById = createdById
        };

        if (request.Images != null)
        {
            foreach (var img in request.Images)
            {
                product.Images.Add(new ProductImage
                {
                    Url = img.Url,
                    AltText = img.AltText,
                    SortOrder = img.SortOrder
                });
            }
        }

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(createdById, "PRODUCT_CREATED", "Product", product.Id.ToString(),
            new Dictionary<string, object> { { "title", product.Title } });

        return Result<ProductDto>.Success(MapToProductDto(product, false, null));
    }

    public async Task<Result<ProductDto>> UpdateProductAsync(Guid id, UpdateProductRequest request, Guid updatedById)
    {
        var product = await _context.Products
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return Result<ProductDto>.Failure("Product not found", 404);
        }

        if (request.Title != null) product.Title = request.Title;
        if (request.Description != null) product.Description = request.Description;
        if (request.Category != null) product.Category = request.Category;
        if (request.Tags != null) product.Tags = request.Tags;
        if (request.Markets != null) product.Markets = request.Markets;
        if (request.Platform != null) product.Platform = request.Platform;
        if (request.ScoreDemand.HasValue) product.ScoreDemand = request.ScoreDemand.Value;
        if (request.ScoreCompetition.HasValue) product.ScoreCompetition = request.ScoreCompetition.Value;
        if (request.ScoreMargin.HasValue) product.ScoreMargin = request.ScoreMargin.Value;
        if (request.PriceMin.HasValue) product.PriceMin = request.PriceMin.Value;
        if (request.PriceMax.HasValue) product.PriceMax = request.PriceMax.Value;
        if (request.SupplierUrl != null) product.SupplierUrl = request.SupplierUrl;
        if (request.SourceUrl != null) product.SourceUrl = request.SourceUrl;
        if (request.IsPublished.HasValue) product.IsPublished = request.IsPublished.Value;

        if (request.Images != null)
        {
            _context.ProductImages.RemoveRange(product.Images);
            product.Images.Clear();
            
            foreach (var img in request.Images)
            {
                product.Images.Add(new ProductImage
                {
                    ProductId = product.Id,
                    Url = img.Url,
                    AltText = img.AltText,
                    SortOrder = img.SortOrder
                });
            }
        }

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(updatedById, "PRODUCT_UPDATED", "Product", product.Id.ToString(),
            new Dictionary<string, object> { { "title", product.Title } });

        return Result<ProductDto>.Success(MapToProductDto(product, false, null));
    }

    public async Task<Result> DeleteProductAsync(Guid id, Guid deletedById)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return Result.Failure("Product not found", 404);
        }

        var title = product.Title;
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(deletedById, "PRODUCT_DELETED", "Product", id.ToString(),
            new Dictionary<string, object> { { "title", title } });

        return Result.Success();
    }

    public async Task<Result> AddFavoriteAsync(Guid productId, Guid userId)
    {
        var productExists = await _context.Products.AnyAsync(p => p.Id == productId);
        if (!productExists)
        {
            return Result.Failure("Product not found", 404);
        }

        var existingFavorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.ProductId == productId);

        if (existingFavorite != null)
        {
            return Result.Success(); // Already favorited
        }

        _context.Favorites.Add(new Favorite
        {
            UserId = userId,
            ProductId = productId
        });

        await _context.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result> RemoveFavoriteAsync(Guid productId, Guid userId)
    {
        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.ProductId == productId);

        if (favorite == null)
        {
            return Result.Success(); // Not favorited
        }

        _context.Favorites.Remove(favorite);
        await _context.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result<PagedResult<ProductDto>>> GetUserFavoritesAsync(Guid userId, PaginationParams pagination)
    {
        var query = _context.Favorites
            .Where(f => f.UserId == userId)
            .Include(f => f.Product)
            .ThenInclude(p => p.Images)
            .Select(f => f.Product);

        var totalCount = await query.CountAsync();

        var products = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        var productIds = products.Select(p => p.Id).ToList();
        var userNotes = await _context.ProductNotes
            .Where(n => n.UserId == userId && productIds.Contains(n.ProductId))
            .ToDictionaryAsync(n => n.ProductId, n => n.Note);

        var items = products.Select(p => MapToProductDto(p, true, userNotes.GetValueOrDefault(p.Id))).ToList();

        return Result<PagedResult<ProductDto>>.Success(new PagedResult<ProductDto>
        {
            Items = items,
            Page = pagination.Page,
            PageSize = pagination.PageSize,
            TotalCount = totalCount
        });
    }

    public async Task<Result<ProductNoteDto>> GetProductNoteAsync(Guid productId, Guid userId)
    {
        var note = await _context.ProductNotes
            .FirstOrDefaultAsync(n => n.UserId == userId && n.ProductId == productId);

        if (note == null)
        {
            return Result<ProductNoteDto>.Failure("Note not found", 404);
        }

        return Result<ProductNoteDto>.Success(new ProductNoteDto(
            note.Id,
            note.ProductId,
            note.Note,
            note.CreatedAt,
            note.UpdatedAt
        ));
    }

    public async Task<Result<ProductNoteDto>> UpdateProductNoteAsync(Guid productId, Guid userId, string noteText)
    {
        var productExists = await _context.Products.AnyAsync(p => p.Id == productId);
        if (!productExists)
        {
            return Result<ProductNoteDto>.Failure("Product not found", 404);
        }

        var note = await _context.ProductNotes
            .FirstOrDefaultAsync(n => n.UserId == userId && n.ProductId == productId);

        if (note == null)
        {
            note = new ProductNote
            {
                UserId = userId,
                ProductId = productId,
                Note = noteText
            };
            _context.ProductNotes.Add(note);
        }
        else
        {
            note.Note = noteText;
        }

        await _context.SaveChangesAsync();

        return Result<ProductNoteDto>.Success(new ProductNoteDto(
            note.Id,
            note.ProductId,
            note.Note,
            note.CreatedAt,
            note.UpdatedAt
        ));
    }

    private static IQueryable<Product> ApplyFilters(IQueryable<Product> query, ProductFilterParams filters)
    {
        if (!string.IsNullOrEmpty(filters.Search))
        {
            var search = filters.Search.ToLower();
            query = query.Where(p => 
                p.Title.ToLower().Contains(search) || 
                (p.Description != null && p.Description.ToLower().Contains(search)));
        }

        if (!string.IsNullOrEmpty(filters.Category))
        {
            query = query.Where(p => p.Category == filters.Category);
        }

        if (!string.IsNullOrEmpty(filters.Platform))
        {
            query = query.Where(p => p.Platform == filters.Platform);
        }

        if (!string.IsNullOrEmpty(filters.Market))
        {
            query = query.Where(p => p.Markets.Contains(filters.Market));
        }

        if (filters.MinDemandScore.HasValue)
        {
            query = query.Where(p => p.ScoreDemand >= filters.MinDemandScore.Value);
        }

        if (filters.MaxCompetitionScore.HasValue)
        {
            query = query.Where(p => p.ScoreCompetition <= filters.MaxCompetitionScore.Value);
        }

        if (filters.MinPrice.HasValue)
        {
            query = query.Where(p => p.PriceMin >= filters.MinPrice.Value);
        }

        if (filters.MaxPrice.HasValue)
        {
            query = query.Where(p => p.PriceMax <= filters.MaxPrice.Value);
        }

        return query;
    }

    private static IQueryable<Product> ApplySorting(IQueryable<Product> query, string? sortBy, bool descending)
    {
        return sortBy?.ToLower() switch
        {
            "title" => descending ? query.OrderByDescending(p => p.Title) : query.OrderBy(p => p.Title),
            "demand" => descending ? query.OrderByDescending(p => p.ScoreDemand) : query.OrderBy(p => p.ScoreDemand),
            "competition" => descending ? query.OrderByDescending(p => p.ScoreCompetition) : query.OrderBy(p => p.ScoreCompetition),
            "margin" => descending ? query.OrderByDescending(p => p.ScoreMargin) : query.OrderBy(p => p.ScoreMargin),
            "price" => descending ? query.OrderByDescending(p => p.PriceMin) : query.OrderBy(p => p.PriceMin),
            _ => descending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt)
        };
    }

    private static ProductDto MapToProductDto(Product product, bool isFavorite, string? userNote, bool redactPremiumFields = false)
    {
        return new ProductDto(
            product.Id,
            product.Title,
            redactPremiumFields ? null : product.Description,
            product.Category,
            product.Tags,
            redactPremiumFields ? new List<string>() : product.Markets,
            product.Platform,
            redactPremiumFields ? null : product.ScoreDemand,
            redactPremiumFields ? null : product.ScoreCompetition,
            redactPremiumFields ? null : product.ScoreMargin,
            redactPremiumFields ? null : product.PriceMin,
            redactPremiumFields ? null : product.PriceMax,
            redactPremiumFields ? null : product.SupplierUrl,
            redactPremiumFields ? null : product.SourceUrl,
            product.IsPublished,
            product.CreatedAt,
            product.UpdatedAt,
            product.Images.OrderBy(i => i.SortOrder)
                .Select(i => new ProductImageDto(i.Id, i.Url, i.AltText, i.SortOrder))
                .ToList(),
            isFavorite,
            userNote
        );
    }
}
