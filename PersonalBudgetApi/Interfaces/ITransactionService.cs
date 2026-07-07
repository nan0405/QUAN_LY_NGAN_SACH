using PersonalBudgetApi.DTOs;

namespace PersonalBudgetApi.Interfaces;

public interface ITransactionService
{
    Task<ApiResponse<List<TransactionDto>>> GetAllAsync(Guid userId, DateTime? fromDate, DateTime? toDate);
    Task<ApiResponse<TransactionDto>> GetByIdAsync(Guid id, Guid userId);
    Task<ApiResponse<TransactionDto>> CreateAsync(Guid userId, CreateTransactionRequestDto request);
    Task<ApiResponse<TransactionDto>> UpdateAsync(Guid id, Guid userId, UpdateTransactionRequestDto request);
    Task<ApiResponse<object>> DeleteAsync(Guid id, Guid userId);
    Task<ApiResponse<List<TransactionDto>>> GetIncomeAsync(Guid userId);
    Task<ApiResponse<List<TransactionDto>>> GetExpenseAsync(Guid userId);
    Task<ApiResponse<List<TransactionDto>>> GetByMonthAsync(Guid userId, int month, int year);
    Task<ApiResponse<List<TransactionDto>>> GetByYearAsync(Guid userId, int year);
}
