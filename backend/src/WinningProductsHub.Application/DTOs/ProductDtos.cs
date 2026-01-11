namespace WinningProductsHub.Application.DTOs;

public record ProductDto(
    Guid Id,
    string Title,
    string Description,
    string Category,
    string[] Tags,
    string[] Markets,
    string Platform,
    int? ScoreDemand,
    int? ScoreCompetition,
    int? ScoreMargin,
    decimal? PriceMin,
    decimal? PriceMax,
    string? SupplierUrl,
    bool IsPremium,
    string[] Images
);

public record ProductPreviewDto(
    Guid Id,
    string Title,
    string Category,
    bool IsPremium
);

public record CreateProductRequest(
    string Title,
    string Description,
    string Category,
    string[] Tags,
    string[] Markets,
    string Platform,
    int ScoreDemand,
    int ScoreCompetition,
    int ScoreMargin,
    decimal PriceMin,
    decimal PriceMax,
    string SupplierUrl,
    bool IsPublished
);
