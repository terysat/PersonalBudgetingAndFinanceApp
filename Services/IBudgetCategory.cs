using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Interface for BudgetCategory Repository
public interface IBudgetCategoryRepository
{
    // Create Budget Category
    Task<Budget> CreateAsync(BudgetCategory budgetCategory);

    // Read One Budget Catergory
    Task<Budget?> ReadAsync(int Id);

    // Read All Budget Categories
    Task<IEnumerable<BudgetCategory>> ReadAllAsync();

    // Update Budget Category
    Task<Budget?> UpdateAsync(int OldId, BudgetCategory budgetCategory);

    // Delete Budget Category
    Task<bool> DeleteAsync(int Id);
}