using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Repository for Category entity
public class DbCategoryRespository: ICategoryRepository
{
    // Dependency injection of ApplicationDbContext
    private readonly ApplicationDbContext _context; 

    // Constructor for DbCategoryRepository
    public DbCategoryRespository(ApplicationDbContext context)
    {
        // Assign the injected ApplicationDbContext to the private field
        _context = context;
    }

    // Read one Category
    public async Task<Category?> ReadAsync (int id)
    {
        // Use Include to load related User and Category entities
        return await _context.Categories.Include(c => c.User).Include(c => c.BudgetCategories).ThenInclude(c => c.Budget).FirstOrDefaultAsync(c => c.CategoryId == id);
    }

    // Read all Categories
    public async Task<IEnumerable<Category>> ReadAllAsync()
    {
        // Use Include to load the related User entity for all categories
        return await _context.Categories.Include(c => c.User).Include(c => c.BudgetCategories).ThenInclude(c => c.Budget).ToListAsync();
    }

    // Create Category
    public async Task<Category> CreateAsync (Category category)
    {
        // Add the new category to the DbSet and save changes
        _context.Categories.Add(category);
        // Save changes to the database
        await _context.SaveChangesAsync();
        // Return the newly created category
        return category;
    }    

    // Update Category
    public async Task<Category?> UpdateAsync(int oldId, Category category)
    {
        // Find the existing category by its ID
        var existing = await _context.Categories.FindAsync(oldId);
        // If the category does not exist, return null
        if (existing is null)
        {
            return null;
        }
        // Update the properties of the existing category with the new values
        existing.CategoryName = category.CategoryName;
        existing.CategoryDescription = category.CategoryDescription;

        // Save changes to the database and return the updated category
        await _context.SaveChangesAsync();
        return existing;
    }

    // Delete Category
    public async Task<bool> DeleteAsync (int id)
    {
        // Find the existing category by its ID
        var existing = await _context.Categories.FindAsync(id);

        // If the category does not exist, return false
        if (existing is null)
        {
            return false;
        }

        // Check if the category has any expenses
        var hasExpenses = await _context.Expenses.AnyAsync(e => e.CategoryId == id);

        // Check if the category has any budgets
        var hasBudgets = await _context.BudgetCategories.AnyAsync(bc => bc.CategoryId == id);

        // Prevenmt deletion if the category is being used
        if (hasExpenses || hasBudgets)
        {
            return false;
        }
        
        // Remove the existing category from the DbSet and save changes
        _context.Categories.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }

    // Add default categories for a user
    public async Task<int> AddDefaultCategoriesAsync(string userId)
    {
        // Define the default category names
        string[] defaultCategories =
        [
            "Housing",
            "Utilities",
            "Groceries",
            "Transportation",
            "Dining Out",
            "Healthcare",
            "Insurance",
            "Entertainment",
            "Shopping",
            "Education",
            "Subscriptions",
            "Debt Payments",
            "Personal Care",
            "Pets",
            "Gifts and Donations",
            "Other"
        ];

        // Retrieve the user's existing category names
        var existingNames = await _context.Categories
            .Where(c => c.UserId == userId)
            .Select(c => c.CategoryName)
            .ToListAsync();

        // Compare category names without case sensitivity
        var existingCategories = existingNames
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        // Create default categories that do not already exist
        var newCategories = defaultCategories
            .Where(name => !existingCategories.Contains(name))
            .Select(name => new Category
            {
                CategoryName = name,
                UserId = userId
            })
            .ToList();

        // Add the new categories to the database
        _context.Categories.AddRange(newCategories);

        // Save all new categories
        await _context.SaveChangesAsync();

        // Return the number of categories added
        return newCategories.Count;
    }
}