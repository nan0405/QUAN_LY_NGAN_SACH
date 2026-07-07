using PersonalBudgetApi.DTOs;
using PersonalBudgetApi.Interfaces;
using PersonalBudgetApi.Models;

namespace PersonalBudgetApi.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;

    public NotificationService(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async Task<ApiResponse<List<NotificationDto>>> GetAllAsync(Guid userId)
    {
        var notifications = await _notificationRepository.GetAllAsync(userId);
        return new ApiResponse<List<NotificationDto>> { Success = true, Message = "Notifications retrieved.", Data = notifications.Select(MapToDto).ToList() };
    }

    public async Task<ApiResponse<object>> MarkAsReadAsync(Guid id, Guid userId)
    {
        var notification = await _notificationRepository.GetByIdAsync(id, userId);
        if (notification == null)
            return new ApiResponse<object> { Success = false, Message = "Notification not found." };

        notification.IsRead = true;
        await _notificationRepository.UpdateAsync(notification);
        return new ApiResponse<object> { Success = true, Message = "Notification marked as read." };
    }

    public async Task<ApiResponse<object>> DeleteAsync(Guid id, Guid userId)
    {
        var notification = await _notificationRepository.GetByIdAsync(id, userId);
        if (notification == null)
            return new ApiResponse<object> { Success = false, Message = "Notification not found." };

        await _notificationRepository.DeleteAsync(notification);
        return new ApiResponse<object> { Success = true, Message = "Notification deleted." };
    }

    private static NotificationDto MapToDto(Notification notification) => new()
    {
        Id = notification.Id,
        Title = notification.Title,
        Message = notification.Message,
        IsRead = notification.IsRead,
        CreatedAt = notification.CreatedAt
    };
}
