using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using WinningProductsHub.Application.Common;
using WinningProductsHub.Application.DTOs.Products;
using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Domain.Entities;
using WinningProductsHub.Infrastructure.Data;
using WinningProductsHub.Infrastructure.Services;
using Xunit;

namespace WinningProductsHub.Tests.Services;

public class ProductServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly Mock<IAuditService> _auditServiceMock;
    private readonly ProductService _productService;

    public ProductServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        _context = new AppDbContext(options);
        _auditServiceMock = new Mock<IAuditService>();
        _productService = new ProductService(_context, _auditServiceMock.Object);

        SeedProducts();
    }

    private void SeedProducts()
    {
        var products = new[]
        {
            new Product
            {
                Title = "LED Lights",
                Category = "Electronics",
                Platform = "Shopify",
                ScoreDemand = 85,
                ScoreCompetition = 45,
                ScoreMargin = 72,
                IsPublished = true,
                Tags = new List<string> { "LED", "Lights" },
                Markets = new List<string> { "US", "UK" }
            },
            new Product
            {
                Title = "Kitchen Blender",
                Category = "Kitchen",
                Platform = "Amazon",
                ScoreDemand = 78,
                ScoreCompetition = 55,
                ScoreMargin = 65,
                IsPublished = true,
                Tags = new List<string> { "Blender", "Kitchen" },
                Markets = new List<string> { "US", "CA" }
            },
            new Product
            {
                Title = "Draft Product",
                Category = "Electronics",
                Platform = "Shopify",
                ScoreDemand = 60,
                ScoreCompetition = 60,
                ScoreMargin = 60,
                IsPublished = false,
                Tags = new List<string>(),
                Markets = new List<string>()
            }
        };

        _context.Products.AddRange(products);
        _context.SaveChanges();
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    [Fact]
    public async Task GetProductsPreviewAsync_ReturnsOnlyPublishedProducts()
    {
        // Arrange
        var filters = new ProductFilterParams(null, null, null, null, null, null, null, null, null, true);
        var pagination = new PaginationParams { Page = 1, PageSize = 10 };

        // Act
        var result = await _productService.GetProductsPreviewAsync(filters, pagination);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Items.Should().HaveCount(2);
        result.Data.Items.Should().OnlyContain(p => p.Title != "Draft Product");
    }

    [Fact]
    public async Task GetProductsPreviewAsync_FiltersByCategory()
    {
        // Arrange
        var filters = new ProductFilterParams(null, "Electronics", null, null, null, null, null, null, null, true);
        var pagination = new PaginationParams { Page = 1, PageSize = 10 };

        // Act
        var result = await _productService.GetProductsPreviewAsync(filters, pagination);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Items.Should().HaveCount(1);
        result.Data.Items.First().Category.Should().Be("Electronics");
    }

    [Fact]
    public async Task GetProductsPreviewAsync_FiltersBySearchTerm()
    {
        // Arrange
        var filters = new ProductFilterParams("LED", null, null, null, null, null, null, null, null, true);
        var pagination = new PaginationParams { Page = 1, PageSize = 10 };

        // Act
        var result = await _productService.GetProductsPreviewAsync(filters, pagination);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Items.Should().HaveCount(1);
        result.Data.Items.First().Title.Should().Contain("LED");
    }

    [Fact]
    public async Task GetProductByIdAsync_WithPremiumAccess_ReturnsFullDetails()
    {
        // Arrange
        var product = await _context.Products.FirstAsync(p => p.Title == "LED Lights");

        // Act
        var result = await _productService.GetProductByIdAsync(product.Id, null, hasPremiumAccess: true);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Title.Should().Be("LED Lights");
        result.Data.ScoreDemand.Should().Be(85);
        result.Data.ScoreCompetition.Should().Be(45);
        result.Data.Markets.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetProductByIdAsync_WithoutPremiumAccess_RedactsPremiumFields()
    {
        // Arrange
        var product = await _context.Products.FirstAsync(p => p.Title == "LED Lights");

        // Act
        var result = await _productService.GetProductByIdAsync(product.Id, null, hasPremiumAccess: false);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Title.Should().Be("LED Lights");
        result.Data.ScoreDemand.Should().BeNull();
        result.Data.ScoreCompetition.Should().BeNull();
        result.Data.Markets.Should().BeEmpty();
        result.Data.SupplierUrl.Should().BeNull();
    }

    [Fact]
    public async Task CreateProductAsync_ValidRequest_CreatesProduct()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new CreateProductRequest(
            Title: "New Product",
            Description: "Description",
            Category: "Electronics",
            Tags: new List<string> { "New" },
            Markets: new List<string> { "US" },
            Platform: "Shopify",
            ScoreDemand: 80,
            ScoreCompetition: 40,
            ScoreMargin: 70,
            PriceMin: 10,
            PriceMax: 30,
            SupplierUrl: "https://example.com",
            SourceUrl: null,
            IsPublished: true,
            Images: null
        );

        // Act
        var result = await _productService.CreateProductAsync(request, userId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Title.Should().Be("New Product");
        result.Data.Category.Should().Be("Electronics");
        
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Title == "New Product");
        product.Should().NotBeNull();
        product!.CreatedById.Should().Be(userId);
    }

    [Fact]
    public async Task AddFavoriteAsync_AddsProductToFavorites()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var product = await _context.Products.FirstAsync(p => p.Title == "LED Lights");

        // Act
        var result = await _productService.AddFavoriteAsync(product.Id, userId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        
        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.ProductId == product.Id);
        favorite.Should().NotBeNull();
    }

    [Fact]
    public async Task RemoveFavoriteAsync_RemovesProductFromFavorites()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var product = await _context.Products.FirstAsync(p => p.Title == "LED Lights");
        
        _context.Favorites.Add(new Favorite { UserId = userId, ProductId = product.Id });
        await _context.SaveChangesAsync();

        // Act
        var result = await _productService.RemoveFavoriteAsync(product.Id, userId);

        // Assert
        result.IsSuccess.Should().BeTrue();
        
        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.ProductId == product.Id);
        favorite.Should().BeNull();
    }

    [Fact]
    public async Task UpdateProductNoteAsync_CreatesOrUpdatesNote()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var product = await _context.Products.FirstAsync(p => p.Title == "LED Lights");

        // Act - Create note
        var result1 = await _productService.UpdateProductNoteAsync(product.Id, userId, "Initial note");

        // Assert
        result1.IsSuccess.Should().BeTrue();
        result1.Data!.Note.Should().Be("Initial note");

        // Act - Update note
        var result2 = await _productService.UpdateProductNoteAsync(product.Id, userId, "Updated note");

        // Assert
        result2.IsSuccess.Should().BeTrue();
        result2.Data!.Note.Should().Be("Updated note");
        
        var notes = await _context.ProductNotes
            .Where(n => n.UserId == userId && n.ProductId == product.Id)
            .ToListAsync();
        notes.Should().HaveCount(1);
    }
}
