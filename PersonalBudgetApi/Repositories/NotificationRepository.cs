using Microsoft.EntityFrameworkCore;
using PersonalBudgetApi.Data;
using PersonalBudgetApi.Interfaces;
using PersonalBudgetApi.Models;

namespace PersonalBudgetApi.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly ApplicationDbContext _context;

    public NotificationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Notification>> GetAllAsync(Guid userId)
    {
        return await _context.Notifications.Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedAt).ToListAsync();
    }

    public async Task<Notification?> GetByIdAsync(Guid id, Guid userId)
    {
        return await _context.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);
    }

    public async Task AddAsync(Notification notification)
    {
        await _context.Notifications.AddAsync(notification);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Notification notification)
    {
        _context.Notifications.Update(notification);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Notification notification)
    {
        _context.Notifications.Remove(notification);
        await _context.SaveChangesAsync();
    }
}
