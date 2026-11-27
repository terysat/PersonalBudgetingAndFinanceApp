
using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Interface for Income Repository
public interface IIncomeRepository
{
    // Create Income
    Task<Income> CreateAsync(Income income);

    // Read one income record belonging to a specific user
    Task<Income?> ReadAsync(int id, string userId);

    // Read all income records belonging to a specific user
    Task<IEnumerable<Income>> ReadAllAsync(string userId);

    // Update an income record belonging to a specific user
    Task<Income?> UpdateAsync(int oldId, string userId, Income income);

    // Delete an income record belonging to a specific user
    Task<bool> DeleteAsync(int id, string userId);
}
