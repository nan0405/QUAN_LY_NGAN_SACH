using Microsoft.EntityFrameworkCore;
using PersonalBudgetApi.Data;
using PersonalBudgetApi.Interfaces;
using PersonalBudgetApi.Models;

namespace PersonalBudgetApi.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly ApplicationDbContext _context;

    public TransactionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Transaction>> GetAllAsync(Guid userId, DateTime? fromDate, DateTime? toDate)
    {
        var query = _context.Transactions.Where(t => t.UserId == userId).AsQueryable();
        if (fromDate.HasValue) query = query.Where(t => t.TransactionDate >= fromDate.Value);
        if (toDate.HasValue) query = query.Where(t => t.TransactionDate <= toDate.Value);
        return await query.OrderByDescending(t => t.TransactionDate).ToListAsync();
    }

    public async Task<List<Transaction>> GetByTypeAsync(Guid userId, string type)
    {
        return await _context.Transactions.Where(t => t.UserId == userId && t.Type.ToLower() == type.ToLower())
            .OrderByDescending(t => t.TransactionDate).ToListAsync();
    }

    public async Task<List<Transaction>> GetByMonthAsync(Guid userId, int month, int year)
    {
        return await _context.Transactions.Where(t => t.UserId == userId && t.TransactionDate.Month == month && t.TransactionDate.Year == year)
            .OrderByDescending(t => t.TransactionDate).ToListAsync();
    }

    public async Task<List<Transaction>> GetByYearAsync(Guid userId, int year)
    {
        return await _context.Transactions.Where(t => t.UserId == userId && t.TransactionDate.Year == year)
            .OrderByDescending(t => t.TransactionDate).ToListAsync();
    }

    public async Task<Transaction?> GetByIdAsync(Guid id, Guid userId)
    {
        return await _context.Transactions.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
    }

    public async Task AddAsync(Transaction transaction)
    {
        await _context.Transactions.AddAsync(transaction);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Transaction transaction)
    {
        _context.Transactions.Update(transaction);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Transaction transaction)
    {
        _context.Transactions.Remove(transaction);
        await _context.SaveChangesAsync();
    }
}
