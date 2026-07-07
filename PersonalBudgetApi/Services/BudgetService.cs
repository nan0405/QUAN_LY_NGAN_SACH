using PersonalBudgetApi.DTOs;
using PersonalBudgetApi.Interfaces;
using PersonalBudgetApi.Models;

namespace PersonalBudgetApi.Services;

public class BudgetService : IBudgetService
{
    private readonly IBudgetRepository _budgetRepository;

    public BudgetService(IBudgetRepository budgetRepository)
    {
        _budgetRepository = budgetRepository;
    }

    public async Task<ApiResponse<List<BudgetDto>>> GetAllAsync(Guid userId)
    {
        var budgets = await _budgetRepository.GetAllAsync(userId);
        return new ApiResponse<List<BudgetDto>> { Success = true, Message = "Budgets retrieved.", Data = budgets.Select(MapToDto).ToList() };
    }

    public async Task<ApiResponse<BudgetDto>> GetByIdAsync(Guid id, Guid userId)
    {
        var budget = await _budgetRepository.GetByIdAsync(id, userId);
        if (budget == null)
            return new ApiResponse<BudgetDto> { Success = false, Message = "Budget not found." };

        return new ApiResponse<BudgetDto> { Success = true, Message = "Budget retrieved.", Data = MapToDto(budget) };
    }

    public async Task<ApiResponse<BudgetDto>> CreateAsync(Guid userId, CreateBudgetRequestDto request)
    {
        if (request.BudgetAmount <= 0)
            return new ApiResponse<BudgetDto> { Success = false, Message = "Budget must be greater than 0." };

        var budget = new Budget
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CategoryId = request.CategoryId,
            BudgetAmount = request.BudgetAmount,
            BudgetMonth = request.BudgetMonth,
            BudgetYear = request.BudgetYear,
            CreatedAt = DateTime.UtcNow
        };

        await _budgetRepository.AddAsync(budget);
        return new ApiResponse<BudgetDto> { Success = true, Message = "Budget created.", Data = MapToDto(budget) };
    }

    public async Task<ApiResponse<BudgetDto>> UpdateAsync(Guid id, Guid userId, UpdateBudgetRequestDto request)
    {
        var budget = await _budgetRepository.GetByIdAsync(id, userId);
        if (budget == null)
            return new ApiResponse<BudgetDto> { Success = false, Message = "Budget not found." };

        if (request.BudgetAmount <= 0)
            return new ApiResponse<BudgetDto> { Success = false, Message = "Budget must be greater than 0." };

        budget.CategoryId = request.CategoryId;
        budget.BudgetAmount = request.BudgetAmount;
        budget.BudgetMonth = request.BudgetMonth;
        budget.BudgetYear = request.BudgetYear;
        await _budgetRepository.UpdateAsync(budget);

        return new ApiResponse<BudgetDto> { Success = true, Message = "Budget updated.", Data = MapToDto(budget) };
    }

    public async Task<ApiResponse<object>> DeleteAsync(Guid id, Guid userId)
    {
        var budget = await _budgetRepository.GetByIdAsync(id, userId);
        if (budget == null)
            return new ApiResponse<object> { Success = false, Message = "Budget not found." };

        await _budgetRepository.DeleteAsync(budget);
        return new ApiResponse<object> { Success = true, Message = "Budget deleted." };
    }

    private static BudgetDto MapToDto(Budget budget) => new()
    {
        Id = budget.Id,
        UserId = budget.UserId,
        CategoryId = budget.CategoryId,
        BudgetAmount = budget.BudgetAmount,
        BudgetMonth = budget.BudgetMonth,
        BudgetYear = budget.BudgetYear,
        CreatedAt = budget.CreatedAt
    };
}
