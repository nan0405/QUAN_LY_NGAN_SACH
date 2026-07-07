using Microsoft.EntityFrameworkCore;
using PersonalBudgetApi.Data;
using PersonalBudgetApi.Interfaces;
using PersonalBudgetApi.Models;

namespace PersonalBudgetApi.Repositories;

public class BudgetRepository : IBudgetRepository
{
    private readonly ApplicationDbContext _context;

    public BudgetRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Budget>> GetAllAsync(Guid userId)
    {
        return await _context.Budgets.Where(b => b.UserId == userId).OrderByDescending(b => b.BudgetYear).ThenByDescending(b => b.BudgetMonth).ToListAsync();
    }

    public async Task<Budget?> GetByIdAsync(Guid id, Guid userId)
    {
        return await _context.Budgets.FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
    }

    public async Task AddAsync(Budget budget)
    {
        await _context.Budgets.AddAsync(budget);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Budget budget)
    {
        _context.Budgets.Update(budget);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Budget budget)
    {
        _context.Budgets.Remove(budget);
        await _context.SaveChangesAsync();
    }
}
