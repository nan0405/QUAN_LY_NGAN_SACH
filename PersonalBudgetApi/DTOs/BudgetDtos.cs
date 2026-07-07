namespace PersonalBudgetApi.DTOs;

public class BudgetDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid CategoryId { get; set; }
    public decimal BudgetAmount { get; set; }
    public int BudgetMonth { get; set; }
    public int BudgetYear { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateBudgetRequestDto
{
    public Guid CategoryId { get; set; }
    public decimal BudgetAmount { get; set; }
    public int BudgetMonth { get; set; }
    public int BudgetYear { get; set; }
}

public class UpdateBudgetRequestDto
{
    public Guid CategoryId { get; set; }
    public decimal BudgetAmount { get; set; }
    public int BudgetMonth { get; set; }
    public int BudgetYear { get; set; }
}
