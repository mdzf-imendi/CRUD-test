using WinningProductsHub.Application.Common;
using WinningProductsHub.Application.DTOs.Auth;
using WinningProductsHub.Application.DTOs.Admin;

namespace WinningProductsHub.Application.Interfaces;

public interface IUserService
{
    Task<Result<UserDto>> GetByIdAsync(Guid userId);
    Task<Result<UserDto>> UpdateProfileAsync(Guid userId, UpdateProfileRequest request);
    Task<Result<PagedResult<AdminUserDto>>> GetAllUsersAsync(PaginationParams pagination, string? search = null);
    Task<Result> UpdateUserStatusAsync(Guid userId, string status, Guid actorId);
    Task<Result> UpdateUserRolesAsync(Guid userId, List<string> roles, Guid actorId);
}
