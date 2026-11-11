using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Interface for Budget Repository
public interface IBudgetRepository
{
    // Create Budget
    Task<Budget> CreateAsync(Budget budget);

    // Read One Budget
    Task<Budget?> ReadAsync(int Id);

    // Read All Budgets
    Task<IEnumerable<Budget>> ReadAllAsync();

    // Update Budget
    Task<Budget?> UpdateAsync(int OldId, Budget budget);

    // Delete Budget
    Task<bool> DeleteAsync(int Id);
}