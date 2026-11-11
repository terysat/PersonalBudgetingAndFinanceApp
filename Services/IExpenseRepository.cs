using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Interface for Expense Repository
public interface IExpenseRepository
{
    // Create Expense
    Task<Expense> CreateAsync(Expense expense);

    // Read One Expense
    Task<Expense?> ReadAsync(int Id);

    // Read All Expenses
    Task<IEnumerable<Expense>> ReadAllAsync();

    // Update Expense
    Task<Expense?> UpdateAsync(int OldId, Expense expense);

    // Delete Expense
    Task<bool> DeleteAsync(int Id);
}