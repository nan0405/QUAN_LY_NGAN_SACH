namespace PersonalBudgetApi.DTOs;

public class DashboardDto
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal CurrentBalance { get; set; }
    public decimal Budget { get; set; }
    public decimal Spent { get; set; }
    public decimal Remaining { get; set; }
    public Dictionary<string, decimal> IncomeByMonth { get; set; } = new();
    public Dictionary<string, decimal> ExpenseByMonth { get; set; } = new();
    public List<TransactionDto> LatestTransactions { get; set; } = new();
}
