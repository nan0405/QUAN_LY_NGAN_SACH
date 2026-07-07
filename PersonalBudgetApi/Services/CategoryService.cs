using PersonalBudgetApi.DTOs;
using PersonalBudgetApi.Interfaces;
using PersonalBudgetApi.Models;

namespace PersonalBudgetApi.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<ApiResponse<List<CategoryDto>>> GetAllAsync(Guid userId)
    {
        var categories = await _categoryRepository.GetAllAsync(userId);
        return new ApiResponse<List<CategoryDto>>
        {
            Success = true,
            Message = "Categories retrieved.",
            Data = categories.Select(MapToDto).ToList()
        };
    }

    public async Task<ApiResponse<CategoryDto>> GetByIdAsync(Guid id, Guid userId)
    {
        var category = await _categoryRepository.GetByIdAsync(id, userId);
        if (category == null)
            return new ApiResponse<CategoryDto> { Success = false, Message = "Category not found." };

        return new ApiResponse<CategoryDto> { Success = true, Message = "Category retrieved.", Data = MapToDto(category) };
    }

    public async Task<ApiResponse<CategoryDto>> CreateAsync(Guid userId, CreateCategoryRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.CategoryName))
            return new ApiResponse<CategoryDto> { Success = false, Message = "CategoryName is required." };

        var category = new Category
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CategoryName = request.CategoryName.Trim(),
            Type = request.Type.ToLowerInvariant(),
            CreatedAt = DateTime.UtcNow
        };

        await _categoryRepository.AddAsync(category);
        return new ApiResponse<CategoryDto> { Success = true, Message = "Category created.", Data = MapToDto(category) };
    }

    public async Task<ApiResponse<CategoryDto>> UpdateAsync(Guid id, Guid userId, UpdateCategoryRequestDto request)
    {
        var category = await _categoryRepository.GetByIdAsync(id, userId);
        if (category == null)
            return new ApiResponse<CategoryDto> { Success = false, Message = "Category not found." };

        if (string.IsNullOrWhiteSpace(request.CategoryName))
            return new ApiResponse<CategoryDto> { Success = false, Message = "CategoryName is required." };

        category.CategoryName = request.CategoryName.Trim();
        category.Type = request.Type.ToLowerInvariant();
        await _categoryRepository.UpdateAsync(category);

        return new ApiResponse<CategoryDto> { Success = true, Message = "Category updated.", Data = MapToDto(category) };
    }

    public async Task<ApiResponse<object>> DeleteAsync(Guid id, Guid userId)
    {
        var category = await _categoryRepository.GetByIdAsync(id, userId);
        if (category == null)
            return new ApiResponse<object> { Success = false, Message = "Category not found." };

        await _categoryRepository.DeleteAsync(category);
        return new ApiResponse<object> { Success = true, Message = "Category deleted." };
    }

    private static CategoryDto MapToDto(Category category) => new()
    {
        Id = category.Id,
        CategoryName = category.CategoryName,
        Type = category.Type,
        CreatedAt = category.CreatedAt
    };
}
