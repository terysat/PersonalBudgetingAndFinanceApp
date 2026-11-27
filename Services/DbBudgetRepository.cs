using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Repository for Budget entity
public class DbBudgetRespository: IBudgetRepository
{
    // Dependency injection of ApplicationDbContext
    private readonly ApplicationDbContext _context; 

    // Constructor for DbBudgetRepository
    public DbBudgetRespository(ApplicationDbContext context)
    {
        // Assign the injected ApplicationDbContext to the private field
        _context = context;
    }

    // Create Budget
    public async Task<Budget> CreateAsync (Budget budget)
    {
        // Add the new budget to the DbSet and save changes
        _context.Budgets.Add(budget);
        // Save changes to the database
        await _context.SaveChangesAsync();
        // Return the newly created budget
        return budget;
    }

    // Read one Budget
    public async Task<Budget?> ReadAsync (int id)
    {
        // Use Include to load related User and Budget entities
        return await _context.Budgets.Include(b => b.User).Include(b => b.BudgetCategories).ThenInclude(b => b.Category).FirstOrDefaultAsync(b => b.BudgetId == id);
    }

    // Read all Budgets
    public async Task<IEnumerable<Budget>> ReadAllAsync()
    {
        // Use Include to load the related User entity for all budgets
        return await _context.Budgets.Include(b => b.User).Include(b => b.BudgetCategories).ThenInclude(bc => bc.Category).ToListAsync();
    }

    // Update Budget
    public async Task<Budget?> UpdateAsync(int oldId, Budget budget)
    {
        // Find the existing budget by its ID
        var existing = await _context.Budgets.FindAsync(oldId);
        // If the budget does not exist, return null
        if (existing is null)
        {
            return null;
        }
        // Update the properties of the existing budget with the new values
        existing.BudgetName = budget.BudgetName;
        existing.Month = budget.Month;
        existing.Year = budget.Year;
        existing.ExpectedIncome = budget.ExpectedIncome;

        // Save changes to the database and return the updated budget
        await _context.SaveChangesAsync();
        return existing;
    }

    // Delete Budget
    public async Task<bool> DeleteAsync (int id)
    {
        // Find the existing budget by its ID
        var existing = await _context.Budgets.FindAsync(id);
        // If the budget does not exist, return false
        if (existing is null)
        {
            return false;
        }
        
        // Remove the existing budget from the DbSet and save changes
        _context.Budgets.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}