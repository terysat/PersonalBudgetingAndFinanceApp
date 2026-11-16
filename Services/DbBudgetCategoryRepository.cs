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
    public async Task<BudgetCategory?> ReadAsync (int Id)
    {
        return await _context.BudgetCategories.Include(bc => bc.Category).Include(bc => bc.Budget).FirstOrDefaultAsync(bc => bc.BudgetCategoryId == Id);
    }

    // Read all BudgetCategories
    public async Task<IEnumerable<BudgetCategory>> ReadAllAsync()
    {
        // Use Include to load the related User entity for all budgetCategories
        return await _context.BudgetCategories.Include(bc => bc.Category).Include(bc => bc.Budget).ToListAsync();
    }

    // Update BudgetCategory
    public async Task<BudgetCategory?> UpdateAsync(int oldId, BudgetCategory budgetCategory)
    {
        // Find the existing budgetCategory by its Id
        var existing = await _context.BudgetCategories.FindAsync(oldId);
        // If the budgetCategory does not exist, return null
        if (existing is null)
        {
            return null;
        }
        // Update the properties of the existing budget with the new values
        // existing.BudgetCategoryName = budgetCategory.BudgetCategoryName;
        existing.BudgetAmount = budgetCategory.BudgetAmount;

        // Save changes to the database and return the updated budgetCategory
        await _context.SaveChangesAsync();
        return existing;
    }

    // Delete Budget
    public async Task<bool> DeleteAsync (int Id)
    {
        // Find the existing budget by its ID
        var existing = await _context.BudgetCategories.FindAsync(Id);
        // If the budget does not exist, return false
        if (existing is null)
        {
            return false;
        }
        
        // Remove the existing budget from the DbSet and save changes
        _context.BudgetCategories.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}