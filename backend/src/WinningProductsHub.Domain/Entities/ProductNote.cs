using WinningProductsHub.Domain.Common;

namespace WinningProductsHub.Domain.Entities;

public class ProductNote : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    
    public string Note { get; set; } = string.Empty;
}
