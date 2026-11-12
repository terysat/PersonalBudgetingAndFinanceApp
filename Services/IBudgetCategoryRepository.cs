using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Interface for BudgetCategory Repository
public interface IBudgetCategoryRepository
{
    // Create Budget Category
    Task<BudgetCategory> CreateAsync(BudgetCategory budgetCategory);

    // Read One Budget Catergory
    Task<BudgetCategory?> ReadAsync(int Id);

    // Read All Budget Categories
    Task<IEnumerable<BudgetCategory>> ReadAllAsync();

    // Update Budget Category
    Task<BudgetCategory?> UpdateAsync(int OldId, BudgetCategory budgetCategory);

    // Delete Budget Category
    Task<bool> DeleteAsync(int Id);
}