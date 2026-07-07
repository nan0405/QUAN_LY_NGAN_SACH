using PersonalBudgetApi.Models;

namespace PersonalBudgetApi.Interfaces;

public interface INotificationRepository
{
    Task<List<Notification>> GetAllAsync(Guid userId);
    Task<Notification?> GetByIdAsync(Guid id, Guid userId);
    Task AddAsync(Notification notification);
    Task UpdateAsync(Notification notification);
    Task DeleteAsync(Notification notification);
}
