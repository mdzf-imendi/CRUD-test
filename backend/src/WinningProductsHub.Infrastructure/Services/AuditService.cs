using Microsoft.EntityFrameworkCore;
using WinningProductsHub.Application.Common;
using WinningProductsHub.Application.DTOs.Admin;
using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Domain.Entities;
using WinningProductsHub.Infrastructure.Data;

namespace WinningProductsHub.Infrastructure.Services;

public class AuditService : IAuditService
{
    private readonly AppDbContext _context;

    public AuditService(AppDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(
        Guid? actorUserId,
        string action,
        string? entityType = null,
        string? entityId = null,
        Dictionary<string, object>? metadata = null,
        string? ipAddress = null,
        string? userAgent = null)
    {
        var auditLog = new AuditLog
        {
            ActorUserId = actorUserId,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Metadata = metadata,
            IpAddress = ipAddress,
            UserAgent = userAgent
        };

        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync();
    }

    public async Task<PagedResult<AuditLogDto>> GetLogsAsync(
        AuditLogFilterParams filters,
        PaginationParams pagination)
    {
        var query = _context.AuditLogs
            .Include(a => a.ActorUser)
            .AsQueryable();

        if (!string.IsNullOrEmpty(filters.Action))
        {
            query = query.Where(a => a.Action.Contains(filters.Action));
        }

        if (!string.IsNullOrEmpty(filters.EntityType))
        {
            query = query.Where(a => a.EntityType == filters.EntityType);
        }

        if (filters.ActorUserId.HasValue)
        {
            query = query.Where(a => a.ActorUserId == filters.ActorUserId);
        }

        if (filters.FromDate.HasValue)
        {
            query = query.Where(a => a.CreatedAt >= filters.FromDate.Value);
        }

        if (filters.ToDate.HasValue)
        {
            query = query.Where(a => a.CreatedAt <= filters.ToDate.Value);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(a => new AuditLogDto(
                a.Id,
                a.ActorUserId,
                a.ActorUser != null ? a.ActorUser.Email : null,
                a.Action,
                a.EntityType,
                a.EntityId,
                a.Metadata,
                a.IpAddress,
                a.CreatedAt
            ))
            .ToListAsync();

        return new PagedResult<AuditLogDto>
        {
            Items = items,
            Page = pagination.Page,
            PageSize = pagination.PageSize,
            TotalCount = totalCount
        };
    }
}
