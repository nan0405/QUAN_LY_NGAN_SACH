using PersonalBudgetApi.DTOs;

namespace PersonalBudgetApi.Interfaces;

public interface IDashboardService
{
    Task<ApiResponse<DashboardDto>> GetDashboardAsync(Guid userId);
}
