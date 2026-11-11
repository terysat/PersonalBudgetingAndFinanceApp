using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Interface for SavingsGoal Repository
public interface ISavingsGoalRepository
{
    // Create SavingsGoal
    Task<SavingsGoal> CreateAsync(SavingsGoal savingsGoal);

    // Read One SavingsGoal
    Task<SavingsGoal?> ReadAsync(int Id);

    // Read All SavingsGoals
    Task<IEnumerable<SavingsGoal>> ReadAllAsync();

    // Update SavingsGoal
    Task<SavingsGoal?> UpdateAsync(int OldId, SavingsGoal savingsGoal);

    // Delete SavingsGoal
    Task<bool> DeleteAsync(int Id);
}