using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Repository for Expense entity
public class DbExpenseRespository: IExpenseRepository
{
    // Dependency injection of ApplicationDbContext
    private readonly ApplicationDbContext _context; 

    // Constructor for DbExpenseRepository
    public DbExpenseRespository(ApplicationDbContext context)
    {
        // Assign the injected ApplicationDbContext to the private field
        _context = context;
    }

    // Create Expense
    public async Task<Expense> CreateAsync (Expense expense)
    {
        // Add the new expense to the DbSet and save changes
        _context.Expenses.Add(expense);
        // Save changes to the database
        await _context.SaveChangesAsync();
        // Return the newly created expense
        return expense;
    }

    // Read one Expense
    public async Task<Expense?> ReadAsync (int Id)
    {
        // Use Include to load related User and Category entities
        return await _context.Expenses.Include(e => e.User).Include(e => e.Category).FirstOrDefaultAsync(e => e.ExpenseId == Id);
    }

    // Read all Expenses
    public async Task<IEnumerable<Expense>> ReadAllAsync()
    {
        // Use Include to load related User and Category entities for all expenses
        return await _context.Expenses.Include(e => e.User).Include(e => e.Category).ToListAsync();
    }

    // Update Expense
    public async Task<Expense?> UpdateAsync(int oldId, Expense expense)
    {
        // Find the existing expense by its ID
        var existing = await _context.Expenses.FindAsync(oldId);
        // If the expense does not exist, return null
        if (existing is null)
        {
            return null;
        }
        // Update the properties of the existing expense with the new values
        existing.ExpenseAmount = expense.ExpenseAmount;
        existing.ExpenseCategory = expense.ExpenseCategory;
        existing.ExpenseDate = expense.ExpenseDate;
        existing.ExpenseDescription = expense.ExpenseDescription;

        // Save changes to the database and return the updated expense
        await _context.SaveChangesAsync();
        return existing;
    }

    // Delete Expense
    public async Task<bool> DeleteAsync (int Id)
    {
        // Find the existing expense by its ID
        var existing = await _context.Expenses.FindAsync(Id);
        // If the expense does not exist, return false
        if (existing is null)
        {
            return false;
        }
        
        // Remove the existing expense from the DbSet and save changes
        _context.Expenses.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}