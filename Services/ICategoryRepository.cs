using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Interface for Category Repository

public interface ICategoryRepository
{
    // Create Category
    Task<Category> CreateAsync(Category category);

    // Read One Category
    Task<Category?> ReadAsync(int Id);

    // Read All Categories
    Task<IEnumerable<Category>> ReadAllAsync();

    // Update Category
    Task<Category?> UpdateAsync(int OldId, Category category);

    // Delete Category
    Task<bool> DeleteAsync(int Id);
}