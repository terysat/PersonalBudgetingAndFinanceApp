using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Interface for BudgetCategory Repository
public interface IBudgetCategoryRepository
{
    // Create Budget Category
    Task<BudgetCategory> CreateAsync(BudgetCategory budgetCategory);

    // Read One Budget Category using both primary key values
    Task<BudgetCategory?> ReadAsync(int budgetId, int categoryId);

    // Read All Budget Categories
    Task<IEnumerable<BudgetCategory>> ReadAllAsync();

    // Update Budget Category using both priamry key values
    Task<BudgetCategory?> UpdateAsync(int budgetId, int categoryId, BudgetCategory budgetCategory);

    // Delete Budget Category using both priamry key values
    Task<bool> DeleteAsync(int budgetId, int categoryId);
}