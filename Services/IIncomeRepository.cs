
using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Interface for Income Repository
public interface IIncomeRepository
{
    // Create Income
    Task<Income> CreateAsync(Income income);

    // Read One Income
    Task<Income?> ReadAsync(int Id);

    // Read All Incomes
    Task<IEnumerable<Income>> ReadAllAsync();

    // Update Income
    Task<Income?> UpdateAsync(int OldId, Income income);

    // Delete Income
    Task<bool> DeleteAsync(int Id);
}
