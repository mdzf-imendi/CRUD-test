using WinningProductsHub.Application.Common;
using WinningProductsHub.Application.DTOs.Admin;

namespace WinningProductsHub.Application.Interfaces;

public interface IAuditService
{
    Task LogAsync(
        Guid? actorUserId,
        string action,
        string? entityType = null,
        string? entityId = null,
        Dictionary<string, object>? metadata = null,
        string? ipAddress = null,
        string? userAgent = null);
    
    Task<PagedResult<AuditLogDto>> GetLogsAsync(
        AuditLogFilterParams filters,
        PaginationParams pagination);
}
