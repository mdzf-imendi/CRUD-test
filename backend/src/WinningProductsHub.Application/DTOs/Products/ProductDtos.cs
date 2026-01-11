namespace WinningProductsHub.Application.DTOs.Products;

public record ProductDto(
    Guid Id,
    string Title,
    string? Description,
    string Category,
    List<string> Tags,
    List<string> Markets,
    string? Platform,
    int? ScoreDemand,
    int? ScoreCompetition,
    int? ScoreMargin,
    decimal? PriceMin,
    decimal? PriceMax,
    string? SupplierUrl,
    string? SourceUrl,
    bool IsPublished,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    List<ProductImageDto> Images,
    bool IsFavorite = false,
    string? UserNote = null
);

public record ProductPreviewDto(
    Guid Id,
    string Title,
    string Category,
    List<string> Tags,
    string? Platform,
    string? ThumbnailUrl,
    DateTime CreatedAt
);

public record ProductImageDto(
    Guid Id,
    string Url,
    string? AltText,
    int SortOrder
);

public record CreateProductRequest(
    string Title,
    string? Description,
    string Category,
    List<string>? Tags,
    List<string>? Markets,
    string? Platform,
    int ScoreDemand,
    int ScoreCompetition,
    int ScoreMargin,
    decimal? PriceMin,
    decimal? PriceMax,
    string? SupplierUrl,
    string? SourceUrl,
    bool IsPublished,
    List<CreateProductImageRequest>? Images
);

public record CreateProductImageRequest(
    string Url,
    string? AltText,
    int SortOrder
);

public record UpdateProductRequest(
    string? Title,
    string? Description,
    string? Category,
    List<string>? Tags,
    List<string>? Markets,
    string? Platform,
    int? ScoreDemand,
    int? ScoreCompetition,
    int? ScoreMargin,
    decimal? PriceMin,
    decimal? PriceMax,
    string? SupplierUrl,
    string? SourceUrl,
    bool? IsPublished,
    List<CreateProductImageRequest>? Images
);

public record ProductFilterParams(
    string? Search,
    string? Category,
    string? Platform,
    string? Market,
    int? MinDemandScore,
    int? MaxCompetitionScore,
    decimal? MinPrice,
    decimal? MaxPrice,
    string? SortBy,
    bool SortDescending = true
);

public record ProductNoteDto(
    Guid Id,
    Guid ProductId,
    string Note,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record UpdateProductNoteRequest(string Note);
