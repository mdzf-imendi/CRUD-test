using WinningProductsHub.Domain.Common;
using WinningProductsHub.Domain.Enums;

namespace WinningProductsHub.Domain.Entities;

public class Role : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public RoleType Type { get; set; }
    public string? Description { get; set; }
    
    // Navigation properties
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
