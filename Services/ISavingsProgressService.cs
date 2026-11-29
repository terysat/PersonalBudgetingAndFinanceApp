
using PersonalBudgetingAndFinanceApp.Models.ViewModels;

namespace PersonalBudgetingAndFinanceApp.Services;

// Defines the operations required to retrieve
// calculated savings goal progress.
public interface ISavingsProgressService
{
    // Retrieves progress for every savings goal
    // belonging to the authenticated user.
    Task<List<SavingsProgressViewModel>> GetAllProgressAsync(
        string userId);

    // Retrieves progress for one savings goal.
    // Returns null if the goal does not exist
    // or belongs to another user.
    Task<SavingsProgressViewModel?> GetProgressAsync(
        int savingsGoalId,
        string userId);
}
