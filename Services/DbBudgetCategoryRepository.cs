using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Repository for BudgetCategory entity
public class DbBudgetCategoryRepository : IBudgetCategoryRepository
{
    // Dependency injection of ApplicationDbContext
    private readonly ApplicationDbContext _context; 

    // Constructor for DbBudgetCategoryRepository
    public DbBudgetCategoryRepository(ApplicationDbContext context)
    {
        // Assign the injected ApplicationDbContext to the private field
        _context = context;
    }

    // Create BudgetCategory
    public async Task<BudgetCategory> CreateAsync(BudgetCategory budgetCategory)
    {
        // Add the new budgetCategory to the DbSet and save changes
        _context.BudgetCategories.Add(budgetCategory);
        // Save changes to the database
        await _context.SaveChangesAsync();
        // Return the newly created budgetCategory
        return budgetCategory;
    }

    // Read one BudgetCategory
    public async Task<BudgetCategory?> ReadAsync (int budgetId, int categoryId)
    {
        // Find the BudgetCategory using borht parts of the primary key
        return await _context.BudgetCategories
            .Include(bc => bc.Category)
            .Include(bc => bc.Budget)
            .FirstOrDefaultAsync(bc => bc.BudgetId == budgetId && bc.CategoryId == categoryId);
    }

    // Read all BudgetCategories
    public async Task<IEnumerable<BudgetCategory>> ReadAllAsync()
    {
        // Use Include to load the related User entity for all budgetCategories
        return await _context.BudgetCategories.Include(bc => bc.Category).Include(bc => bc.Budget).ToListAsync();
    }

    // Update BudgetCategory
    public async Task<BudgetCategory?> UpdateAsync(int budgetId, int categoryId, BudgetCategory budgetCategory)
    {
        // Find the existing budgetCategory using both primary keys
        var existing = await _context.BudgetCategories.FindAsync(budgetId, categoryId);
        // If the budgetCategory does not exist, return null
        if (existing is null)
        {
            return null;
        }
        // Update the properties of the existing budget with the new values
        existing.BudgetAmount = budgetCategory.BudgetAmount;

        // Save changes to the database and return the updated budgetCategory
        await _context.SaveChangesAsync();
        return existing;
    }

    // Delete Budget
    public async Task<bool> DeleteAsync (int budgetId, int categoryId)
    {
        // Find the existing budget using both primary keys
        var existing = await _context.BudgetCategories.FindAsync(budgetId, categoryId);
        // If the budget does not exist, return false
        if (existing is null)
        {
            return false;
        }
        
        // Remove the existing budget from the DbSet and save changes
        _context.BudgetCategories.Remove(existing);

        // Save changes to the database
        await _context.SaveChangesAsync();
        return true;
    }
}