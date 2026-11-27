
using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Repository for managing user income records.
public class IncomeRepository : IIncomeRepository
{
    private readonly ApplicationDbContext _context;

    // Constructor
    public IncomeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    // Create Income
    public async Task<Income> CreateAsync(Income income)
    {
        await _context.Incomes.AddAsync(income);
        await _context.SaveChangesAsync();

        return income;
    }

    // Read One Income - only for the specified user
    public async Task<Income?> ReadAsync(int Id, string UserId)
    {
        return await _context.Incomes
            .FirstOrDefaultAsync(i =>
                i.IncomeId == Id &&
                i.UserId == UserId);
    }

    // Read All Incomes - only for the specified user
    public async Task<IEnumerable<Income>> ReadAllAsync(string UserId)
    {
        return await _context.Incomes
            .Where(i => i.UserId == UserId)
            .OrderByDescending(i => i.IncomeDate)
            .ToListAsync();
    }

    // Update Income - only if the record belongs to the specified user
    public async Task<Income?> UpdateAsync(
        int OldId,
        string UserId,
        Income income)
    {
        var existingIncome = await _context.Incomes
            .FirstOrDefaultAsync(i =>
                i.IncomeId == OldId &&
                i.UserId == UserId);

        if (existingIncome == null)
        {
            return null;
        }

        existingIncome.IncomeAmount = income.IncomeAmount;
        existingIncome.IncomeSource = income.IncomeSource;
        existingIncome.IncomeDate = income.IncomeDate;
        existingIncome.IncomeDescription = income.IncomeDescription;

        await _context.SaveChangesAsync();

        return existingIncome;
    }

    // Delete Income - only if the record belongs to the specified user
    public async Task<bool> DeleteAsync(int Id, string UserId)
    {
        var income = await _context.Incomes
            .FirstOrDefaultAsync(i =>
                i.IncomeId == Id &&
                i.UserId == UserId);

        if (income == null)
        {
            return false;
        }

        _context.Incomes.Remove(income);
        await _context.SaveChangesAsync();

        return true;
    }
}
