using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Interface for SavingsContribution Repository
public interface ISavingsContributionRepository
{
    // Create SavingsContribution
    Task<SavingsContribution> CreateAsync(SavingsContribution savingsContribution);

    // Read One SavingsContribution
    Task<SavingsContribution?> ReadAsync(int Id);

    // Read All SavingsContributions
    Task<IEnumerable<SavingsContribution>> ReadAllAsync();

    // Update SavingsContribution
    Task<SavingsContribution?> UpdateAsync(int OldId, SavingsContribution savingsContribution);

    // Delete SavingsContribution
    Task<bool> DeleteAsync(int Id);
}