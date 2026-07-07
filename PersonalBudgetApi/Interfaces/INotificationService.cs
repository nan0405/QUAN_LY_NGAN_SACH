using PersonalBudgetApi.DTOs;

namespace PersonalBudgetApi.Interfaces;

public interface INotificationService
{
    Task<ApiResponse<List<NotificationDto>>> GetAllAsync(Guid userId);
    Task<ApiResponse<object>> MarkAsReadAsync(Guid id, Guid userId);
    Task<ApiResponse<object>> DeleteAsync(Guid id, Guid userId);
}
