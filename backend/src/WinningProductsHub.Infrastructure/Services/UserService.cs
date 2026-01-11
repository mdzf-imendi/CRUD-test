using Microsoft.EntityFrameworkCore;
using WinningProductsHub.Application.Common;
using WinningProductsHub.Application.DTOs.Auth;
using WinningProductsHub.Application.DTOs.Admin;
using WinningProductsHub.Application.Interfaces;
using WinningProductsHub.Domain.Entities;
using WinningProductsHub.Domain.Enums;
using WinningProductsHub.Infrastructure.Data;

namespace WinningProductsHub.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;
    private readonly IAuditService _auditService;

    public UserService(AppDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<Result<UserDto>> GetByIdAsync(Guid userId)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            return Result<UserDto>.Failure("User not found", 404);
        }

        return Result<UserDto>.Success(MapToUserDto(user));
    }

    public async Task<Result<UserDto>> UpdateProfileAsync(Guid userId, UpdateProfileRequest request)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            return Result<UserDto>.Failure("User not found", 404);
        }

        if (request.FirstName != null) user.FirstName = request.FirstName;
        if (request.LastName != null) user.LastName = request.LastName;

        await _context.SaveChangesAsync();

        return Result<UserDto>.Success(MapToUserDto(user));
    }

    public async Task<Result<PagedResult<AdminUserDto>>> GetAllUsersAsync(PaginationParams pagination, string? search = null)
    {
        var query = _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .Include(u => u.Subscriptions)
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            search = search.ToLower();
            query = query.Where(u => 
                u.Email.ToLower().Contains(search) ||
                (u.FirstName != null && u.FirstName.ToLower().Contains(search)) ||
                (u.LastName != null && u.LastName.ToLower().Contains(search)));
        }

        var totalCount = await query.CountAsync();

        var users = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        var items = users.Select(MapToAdminUserDto).ToList();

        return Result<PagedResult<AdminUserDto>>.Success(new PagedResult<AdminUserDto>
        {
            Items = items,
            Page = pagination.Page,
            PageSize = pagination.PageSize,
            TotalCount = totalCount
        });
    }

    public async Task<Result> UpdateUserStatusAsync(Guid userId, string status, Guid actorId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            return Result.Failure("User not found", 404);
        }

        if (!Enum.TryParse<UserStatus>(status, true, out var userStatus))
        {
            return Result.Failure("Invalid status", 400);
        }

        var oldStatus = user.Status;
        user.Status = userStatus;
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(actorId, "USER_STATUS_CHANGED", "User", userId.ToString(),
            new Dictionary<string, object>
            {
                { "oldStatus", oldStatus.ToString() },
                { "newStatus", userStatus.ToString() }
            });

        return Result.Success();
    }

    public async Task<Result> UpdateUserRolesAsync(Guid userId, List<string> roleNames, Guid actorId)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            return Result.Failure("User not found", 404);
        }

        var roles = await _context.Roles
            .Where(r => roleNames.Contains(r.Name))
            .ToListAsync();

        if (roles.Count != roleNames.Count)
        {
            return Result.Failure("One or more roles not found", 400);
        }

        var oldRoles = user.UserRoles.Select(ur => ur.Role.Name).ToList();

        // Remove existing roles
        _context.UserRoles.RemoveRange(user.UserRoles);

        // Add new roles
        foreach (var role in roles)
        {
            user.UserRoles.Add(new UserRole { UserId = userId, RoleId = role.Id });
        }

        await _context.SaveChangesAsync();

        await _auditService.LogAsync(actorId, "USER_ROLES_CHANGED", "User", userId.ToString(),
            new Dictionary<string, object>
            {
                { "oldRoles", oldRoles },
                { "newRoles", roleNames }
            });

        return Result.Success();
    }

    private static UserDto MapToUserDto(User user)
    {
        return new UserDto(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.EmailVerified,
            user.Status.ToString(),
            user.UserRoles.Select(ur => ur.Role.Name),
            user.CreatedAt
        );
    }

    private static AdminUserDto MapToAdminUserDto(User user)
    {
        var activeSubscription = user.Subscriptions
            .Where(s => s.Status == SubscriptionStatus.Active || 
                        s.Status == SubscriptionStatus.Trialing ||
                        (s.Status == SubscriptionStatus.Canceled && s.CurrentPeriodEnd > DateTime.UtcNow))
            .OrderByDescending(s => s.CurrentPeriodEnd)
            .FirstOrDefault();

        return new AdminUserDto(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.EmailVerified,
            user.Status.ToString(),
            user.UserRoles.Select(ur => ur.Role.Name),
            user.CreatedAt,
            activeSubscription != null
                ? new SubscriptionSummaryDto(
                    activeSubscription.PlanCode,
                    activeSubscription.Status.ToString(),
                    activeSubscription.CurrentPeriodEnd,
                    activeSubscription.CancelAtPeriodEnd)
                : null
        );
    }
}
