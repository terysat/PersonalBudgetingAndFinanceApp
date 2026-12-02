using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Defines CRRUD operations for savings contributions.
public interface ISavingsContributionRepository
{
    // Create a savings contribution.
    Task<SavingsContribution?> CreateAsync(
        SavingsContribution savingsContribution,
        string userId);

    // Read one savings contribution.
    Task<SavingsContribution?> ReadAsync(
        int id,
        string userId);

    // Read all savings contributions.
    Task<IEnumerable<SavingsContribution>> ReadAllAsync(
        string userId);

    // Update a savings contribution.
    Task<SavingsContribution?> UpdateAsync(
        int oldId,
        string userId,
        SavingsContribution savingsContribution);

    // Delete a savings contribution.
    Task<bool> DeleteAsync(
        int id,
        string userId);
}