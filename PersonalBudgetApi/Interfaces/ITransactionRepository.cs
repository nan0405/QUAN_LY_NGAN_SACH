using PersonalBudgetApi.Models;

namespace PersonalBudgetApi.Interfaces;

public interface ITransactionRepository
{
    Task<List<Transaction>> GetAllAsync(Guid userId, DateTime? fromDate, DateTime? toDate);
    Task<List<Transaction>> GetByTypeAsync(Guid userId, string type);
    Task<List<Transaction>> GetByMonthAsync(Guid userId, int month, int year);
    Task<List<Transaction>> GetByYearAsync(Guid userId, int year);
    Task<Transaction?> GetByIdAsync(Guid id, Guid userId);
    Task AddAsync(Transaction transaction);
    Task UpdateAsync(Transaction transaction);
    Task DeleteAsync(Transaction transaction);
}
