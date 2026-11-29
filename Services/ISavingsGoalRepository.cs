using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Interface defining the CRRUD operations for savings goals.
public interface ISavingsGoalRepository
{
    // Create a new savings goal.
    Task<SavingsGoal> CreateAsync(SavingsGoal savingsGoal);

    // Read one savings goal belonging to the specified user.
    // Returns null if the goal does not exist.
    Task<SavingsGoal?> ReadAsync(int Id, string UserId);

    // Read all savings goals belonging to the specified user.
    Task<IEnumerable<SavingsGoal>> ReadAllAsync(string UserId);

    // Update an existing savings goal belonging to the user.
    // Returns null if the goal does not exist.
    Task<SavingsGoal?> UpdateAsync(
        int OldId,
        string UserId,
        SavingsGoal savingsGoal);

    // Delete a savings goal belonging to the user.
    // Returns false if the goal does not exist.
    Task<bool> DeleteAsync(int Id, string UserId);
}