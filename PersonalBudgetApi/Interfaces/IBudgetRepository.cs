using PersonalBudgetApi.Models;

namespace PersonalBudgetApi.Interfaces;

public interface IBudgetRepository
{
    Task<List<Budget>> GetAllAsync(Guid userId);
    Task<Budget?> GetByIdAsync(Guid id, Guid userId);
    Task AddAsync(Budget budget);
    Task UpdateAsync(Budget budget);
    Task DeleteAsync(Budget budget);
}
