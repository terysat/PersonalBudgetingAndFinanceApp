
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

    // Read One Income
    public async Task<Income?> ReadAsync(int Id)
    {
        return await _context.Incomes
            .FirstOrDefaultAsync(i => i.IncomeId == Id);
    }

    // Read All Incomes
    public async Task<IEnumerable<Income>> ReadAllAsync()
    {
        return await _context.Incomes
            .OrderByDescending(i => i.IncomeDate)
            .ToListAsync();
    }

    // Update Income
    public async Task<Income?> UpdateAsync(int OldId, Income income)
    {
        var existingIncome = await _context.Incomes
            .FirstOrDefaultAsync(i => i.IncomeId == OldId);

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

    // Delete Income
    public async Task<bool> DeleteAsync(int Id)
    {
        var income = await _context.Incomes
            .FirstOrDefaultAsync(i => i.IncomeId == Id);

        if (income == null)
        {
            return false;
        }

        _context.Incomes.Remove(income);

        await _context.SaveChangesAsync();

        return true;
    }
}
