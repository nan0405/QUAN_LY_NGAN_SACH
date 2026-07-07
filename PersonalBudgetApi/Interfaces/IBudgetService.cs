using PersonalBudgetApi.DTOs;

namespace PersonalBudgetApi.Interfaces;

public interface IBudgetService
{
    Task<ApiResponse<List<BudgetDto>>> GetAllAsync(Guid userId);
    Task<ApiResponse<BudgetDto>> GetByIdAsync(Guid id, Guid userId);
    Task<ApiResponse<BudgetDto>> CreateAsync(Guid userId, CreateBudgetRequestDto request);
    Task<ApiResponse<BudgetDto>> UpdateAsync(Guid id, Guid userId, UpdateBudgetRequestDto request);
    Task<ApiResponse<object>> DeleteAsync(Guid id, Guid userId);
}
