using PersonalBudgetApi.DTOs;
using PersonalBudgetApi.Interfaces;
using PersonalBudgetApi.Models;

namespace PersonalBudgetApi.Services;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;

    public TransactionService(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task<ApiResponse<List<TransactionDto>>> GetAllAsync(Guid userId, DateTime? fromDate, DateTime? toDate)
    {
        var transactions = await _transactionRepository.GetAllAsync(userId, fromDate, toDate);
        return new ApiResponse<List<TransactionDto>> { Success = true, Message = "Transactions retrieved.", Data = transactions.Select(MapToDto).ToList() };
    }

    public async Task<ApiResponse<TransactionDto>> GetByIdAsync(Guid id, Guid userId)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id, userId);
        if (transaction == null)
            return new ApiResponse<TransactionDto> { Success = false, Message = "Transaction not found." };

        return new ApiResponse<TransactionDto> { Success = true, Message = "Transaction retrieved.", Data = MapToDto(transaction) };
    }

    public async Task<ApiResponse<TransactionDto>> CreateAsync(Guid userId, CreateTransactionRequestDto request)
    {
        if (request.Amount <= 0)
            return new ApiResponse<TransactionDto> { Success = false, Message = "Amount must be greater than 0." };

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CategoryId = request.CategoryId,
            Type = request.Type.ToLowerInvariant(),
            Amount = request.Amount,
            Description = request.Description,
            TransactionDate = request.TransactionDate,
            CreatedAt = DateTime.UtcNow
        };

        await _transactionRepository.AddAsync(transaction);
        return new ApiResponse<TransactionDto> { Success = true, Message = "Transaction created.", Data = MapToDto(transaction) };
    }

    public async Task<ApiResponse<TransactionDto>> UpdateAsync(Guid id, Guid userId, UpdateTransactionRequestDto request)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id, userId);
        if (transaction == null)
            return new ApiResponse<TransactionDto> { Success = false, Message = "Transaction not found." };

        if (request.Amount <= 0)
            return new ApiResponse<TransactionDto> { Success = false, Message = "Amount must be greater than 0." };

        transaction.CategoryId = request.CategoryId;
        transaction.Type = request.Type.ToLowerInvariant();
        transaction.Amount = request.Amount;
        transaction.Description = request.Description;
        transaction.TransactionDate = request.TransactionDate;
        await _transactionRepository.UpdateAsync(transaction);

        return new ApiResponse<TransactionDto> { Success = true, Message = "Transaction updated.", Data = MapToDto(transaction) };
    }

    public async Task<ApiResponse<object>> DeleteAsync(Guid id, Guid userId)
    {
        var transaction = await _transactionRepository.GetByIdAsync(id, userId);
        if (transaction == null)
            return new ApiResponse<object> { Success = false, Message = "Transaction not found." };

        await _transactionRepository.DeleteAsync(transaction);
        return new ApiResponse<object> { Success = true, Message = "Transaction deleted." };
    }

    public async Task<ApiResponse<List<TransactionDto>>> GetIncomeAsync(Guid userId)
    {
        var transactions = await _transactionRepository.GetByTypeAsync(userId, "income");
        return new ApiResponse<List<TransactionDto>> { Success = true, Message = "Income transactions retrieved.", Data = transactions.Select(MapToDto).ToList() };
    }

    public async Task<ApiResponse<List<TransactionDto>>> GetExpenseAsync(Guid userId)
    {
        var transactions = await _transactionRepository.GetByTypeAsync(userId, "expense");
        return new ApiResponse<List<TransactionDto>> { Success = true, Message = "Expense transactions retrieved.", Data = transactions.Select(MapToDto).ToList() };
    }

    public async Task<ApiResponse<List<TransactionDto>>> GetByMonthAsync(Guid userId, int month, int year)
    {
        var transactions = await _transactionRepository.GetByMonthAsync(userId, month, year);
        return new ApiResponse<List<TransactionDto>> { Success = true, Message = "Transactions by month retrieved.", Data = transactions.Select(MapToDto).ToList() };
    }

    public async Task<ApiResponse<List<TransactionDto>>> GetByYearAsync(Guid userId, int year)
    {
        var transactions = await _transactionRepository.GetByYearAsync(userId, year);
        return new ApiResponse<List<TransactionDto>> { Success = true, Message = "Transactions by year retrieved.", Data = transactions.Select(MapToDto).ToList() };
    }

    private static TransactionDto MapToDto(Transaction transaction) => new()
    {
        Id = transaction.Id,
        UserId = transaction.UserId,
        CategoryId = transaction.CategoryId,
        Type = transaction.Type,
        Amount = transaction.Amount,
        Description = transaction.Description,
        TransactionDate = transaction.TransactionDate,
        CreatedAt = transaction.CreatedAt
    };
}
