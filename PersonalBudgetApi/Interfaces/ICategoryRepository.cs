using PersonalBudgetApi.Models;

namespace PersonalBudgetApi.Interfaces;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync(Guid userId);
    Task<Category?> GetByIdAsync(Guid id, Guid userId);
    Task AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(Category category);
}
