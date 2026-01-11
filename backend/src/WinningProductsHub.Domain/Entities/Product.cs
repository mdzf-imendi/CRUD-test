using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;

namespace WinningProductsHub.Domain.Entities;

public class Product : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    
    // Stored as JSONB in EF Core
    public string[] Tags { get; set; } = Array.Empty<string>();
    public string[] Markets { get; set; } = Array.Empty<string>();
    
    public string Platform { get; set; } = string.Empty; // Shopify, Amazon, etc.
    
    // Scores
    public int ScoreDemand { get; set; }
    public int ScoreCompetition { get; set; }
    public int ScoreMargin { get; set; }
    
    public decimal PriceMin { get; set; }
    public decimal PriceMax { get; set; }
    public string SupplierUrl { get; set; } = string.Empty;
    
    public bool IsPublished { get; set; } = false;
    public Guid CreatedBy { get; set; }

    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<ProductNote> Notes { get; set; } = new List<ProductNote>();
}
