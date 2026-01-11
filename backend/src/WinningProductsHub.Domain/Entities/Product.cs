using WinningProductsHub.Domain.Common;

namespace WinningProductsHub.Domain.Entities;

public class Product : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
    public List<string> Markets { get; set; } = new();  // Countries/regions
    public string? Platform { get; set; }  // Shopify, Amazon, Etsy, etc.
    
    // Scoring fields (1-100)
    public int ScoreDemand { get; set; }
    public int ScoreCompetition { get; set; }
    public int ScoreMargin { get; set; }
    
    // Price range
    public decimal? PriceMin { get; set; }
    public decimal? PriceMax { get; set; }
    
    // External links
    public string? SupplierUrl { get; set; }
    public string? SourceUrl { get; set; }
    
    // Metadata
    public Guid? CreatedById { get; set; }
    public User? CreatedBy { get; set; }
    public bool IsPublished { get; set; }
    
    // Navigation properties
    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<ProductNote> Notes { get; set; } = new List<ProductNote>();
}
