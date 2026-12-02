using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Interface for Category Repository

public interface ICategoryRepository
{
    // Read One Category
    Task<Category?> ReadAsync(int id);

    // Read All Categories
    Task<IEnumerable<Category>> ReadAllAsync();

    // Create Category
    Task<Category> CreateAsync(Category category);

    // Update Category
    Task<Category?> UpdateAsync(int OldId, Category category);

    // Delete Category
    Task<bool> DeleteAsync(int id);

    // Add missing default categories for a user
    Task<int> AddDefaultCategoriesAsync(string userId);
}