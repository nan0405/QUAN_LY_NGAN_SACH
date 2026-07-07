using PersonalBudgetApi.DTOs;
using PersonalBudgetApi.Interfaces;
using PersonalBudgetApi.Models;

namespace PersonalBudgetApi.Services;

public class DashboardService : IDashboardService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IBudgetRepository _budgetRepository;

    public DashboardService(ITransactionRepository transactionRepository, IBudgetRepository budgetRepository)
    {
        _transactionRepository = transactionRepository;
        _budgetRepository = budgetRepository;
    }

    public async Task<ApiResponse<DashboardDto>> GetDashboardAsync(Guid userId)
    {
        var transactions = await _transactionRepository.GetAllAsync(userId, null, null);
        var budgets = await _budgetRepository.GetAllAsync(userId);

        var totalIncome = transactions.Where(t => t.Type == "income").Sum(t => t.Amount);
        var totalExpense = transactions.Where(t => t.Type == "expense").Sum(t => t.Amount);
        var currentBalance = totalIncome - totalExpense;
        var budget = budgets.Sum(b => b.BudgetAmount);
        var spent = totalExpense;
        var remaining = budget - spent;

        var incomeByMonth = transactions.Where(t => t.Type == "income")
            .GroupBy(t => new { t.TransactionDate.Year, t.TransactionDate.Month })
            .ToDictionary(g => $"{g.Key.Year}-{g.Key.Month:D2}", g => g.Sum(t => t.Amount));

        var expenseByMonth = transactions.Where(t => t.Type == "expense")
            .GroupBy(t => new { t.TransactionDate.Year, t.TransactionDate.Month })
            .ToDictionary(g => $"{g.Key.Year}-{g.Key.Month:D2}", g => g.Sum(t => t.Amount));

        var latestTransactions = transactions.Take(10).Select(MapToDto).ToList();

        return new ApiResponse<DashboardDto>
        {
            Success = true,
            Message = "Dashboard data retrieved.",
            Data = new DashboardDto
            {
                TotalIncome = totalIncome,
                TotalExpense = totalExpense,
                CurrentBalance = currentBalance,
                Budget = budget,
                Spent = spent,
                Remaining = remaining,
                IncomeByMonth = incomeByMonth,
                ExpenseByMonth = expenseByMonth,
                LatestTransactions = latestTransactions
            }
        };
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
