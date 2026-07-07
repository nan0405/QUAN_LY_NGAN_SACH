using PersonalBudgetApi.DTOs;

namespace PersonalBudgetApi.Interfaces;

public interface ICategoryService
{
    Task<ApiResponse<List<CategoryDto>>> GetAllAsync(Guid userId);
    Task<ApiResponse<CategoryDto>> GetByIdAsync(Guid id, Guid userId);
    Task<ApiResponse<CategoryDto>> CreateAsync(Guid userId, CreateCategoryRequestDto request);
    Task<ApiResponse<CategoryDto>> UpdateAsync(Guid id, Guid userId, UpdateCategoryRequestDto request);
    Task<ApiResponse<object>> DeleteAsync(Guid id, Guid userId);
}
