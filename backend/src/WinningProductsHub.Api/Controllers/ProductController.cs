using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WinningProductsHub.Application.DTOs;
using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Domain.Entities;
using WinningProductsHub.Infrastructure.Persistence;

namespace WinningProductsHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ISubscriptionAccessService _subscriptionService;

    public ProductController(AppDbContext context, ISubscriptionAccessService subscriptionService)
    {
        _context = context;
        _subscriptionService = subscriptionService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> GetProducts([FromQuery] string? search, [FromQuery] string? category, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var query = _context.Products.AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(p => p.Title.Contains(search) || p.Description.Contains(search));
        }

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(p => p.Category == category);
        }

        // Pagination
        var totalItems = await query.CountAsync();
        var products = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(p => p.Images)
            .ToListAsync();

        // Check Access
        bool hasAccess = false;
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value; // Assuming "id" claim is NameIdentifier or custom "id"
        // Actually AuthService uses "id" claim
        var idClaim = User.FindFirst("id");
        if (idClaim != null && Guid.TryParse(idClaim.Value, out var userId))
        {
            hasAccess = await _subscriptionService.HasPremiumAccessAsync(userId);
            // Admins also have access
            if (User.IsInRole("SUPER_ADMIN") || User.IsInRole("ADMIN")) hasAccess = true;
        }

        var result = products.Select(p =>
        {
            if (hasAccess)
            {
                return (object)new ProductDto(
                    p.Id, p.Title, p.Description, p.Category, p.Tags, p.Markets, p.Platform,
                    p.ScoreDemand, p.ScoreCompetition, p.ScoreMargin, p.PriceMin, p.PriceMax, p.SupplierUrl,
                    true, p.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).ToArray()
                );
            }
            else
            {
                return (object)new ProductPreviewDto(
                    p.Id, p.Title, p.Category, false
                );
            }
        });

        return Ok(new { Total = totalItems, Page = page, PageSize = pageSize, Items = result });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(Guid id)
    {
        var p = await _context.Products.Include(pi => pi.Images).FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return NotFound();

        bool hasAccess = false;
        var idClaim = User.FindFirst("id");
        if (idClaim != null && Guid.TryParse(idClaim.Value, out var userId))
        {
            hasAccess = await _subscriptionService.HasPremiumAccessAsync(userId);
            if (User.IsInRole("SUPER_ADMIN") || User.IsInRole("ADMIN")) hasAccess = true;
        }

        if (!hasAccess)
        {
            return Forbid("Requires active subscription");
        }

        return Ok(new ProductDto(
            p.Id, p.Title, p.Description, p.Category, p.Tags, p.Markets, p.Platform,
            p.ScoreDemand, p.ScoreCompetition, p.ScoreMargin, p.PriceMin, p.PriceMax, p.SupplierUrl,
            true, p.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).ToArray()
        ));
    }

    [HttpPost]
    [Authorize(Roles = "SUPER_ADMIN,ADMIN")]
    public async Task<ActionResult> CreateProduct(CreateProductRequest request)
    {
        var idClaim = User.FindFirst("id");
        Guid.TryParse(idClaim?.Value, out var userId);

        var product = new Product
        {
            Title = request.Title,
            Description = request.Description,
            Category = request.Category,
            Tags = request.Tags,
            Markets = request.Markets,
            Platform = request.Platform,
            ScoreDemand = request.ScoreDemand,
            ScoreCompetition = request.ScoreCompetition,
            ScoreMargin = request.ScoreMargin,
            PriceMin = request.PriceMin,
            PriceMax = request.PriceMax,
            SupplierUrl = request.SupplierUrl,
            IsPublished = request.IsPublished,
            CreatedBy = userId
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, new { id = product.Id });
    }
}
