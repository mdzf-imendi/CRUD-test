using WinningProductsHub.Application.DTOs.Admin;

namespace WinningProductsHub.Application.Interfaces;

public interface IAdminService
{
    Task<DashboardMetricsDto> GetDashboardMetricsAsync();
}
