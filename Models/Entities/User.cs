using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace PersonalBudgetingAndFinanceApp.Models.Entities;

// Class for an application user
public class User : IdentityUser
{
    // IdentityUser already provides:
    // Id, UserName, Email, PasswordHash, etc.

    // First name
    [Required]
    [StringLength (128)]
    public string FirstName {get; set;} = string.Empty;

    // Middle name, can be null
    [StringLength (128)]
    public string? MiddleName {get; set;}

    // Last name
    [Required]
    [StringLength (128)]
    public string LastName {get; set;} = string.Empty;

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // ---------- One-to-many ----------

    // User -> Income // one user can have many sources of income
    public ICollection<Income> Incomes {get; set;} = [];

    // User -> Expense // one user can have many expenses
    public ICollection<Expense> Expenses {get; set;} = [];

    // User -> Budget // one user can have many budgets
    public ICollection<Budget> Budgets {get; set;} = [];

    // User -> SavingsGoal // one user can have many savings goals
    public ICollection<SavingsGoal> SavingsGoals {get; set;} = [];

    // User -> Category // one user can have multiple categories -- not necessary, but allows users to create their own categories for expenses/budgets
    public ICollection<Category> Categories {get; set;} = [];

}