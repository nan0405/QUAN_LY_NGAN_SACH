namespace PersonalBudgetApi.DTOs;

public class CategoryDto
{
    public Guid Id { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class CreateCategoryRequestDto
{
    public string CategoryName { get; set; } = string.Empty;
    public string Type { get; set; } = "expense";
}

public class UpdateCategoryRequestDto
{
    public string CategoryName { get; set; } = string.Empty;
    public string Type { get; set; } = "expense";
}
