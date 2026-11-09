using System.ComponentModel.DataAnnotations;
namespace PersonalBudgetingAndFinanceApp.Models.Entities;

public class User
{
    // primary key
    public int UserId {get; set;}

    // first name
    [StringLength (128)]
    public string FirstName {get; set;} = string.Empty;

    // middle name, can be null
    [StringLength (128)]
    public string? MiddleName {get; set;}

    // last name
    [StringLength (128)]
    public string LastName {get; set;} = string.Empty;

    // email
    [StringLength (128)]
    public string Email {get; set;} = string.Empty;

    // password **GONNA NEED TO FIX THIS ONE***
    public string Password {get; set;} = string.Empty;

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // One-to-many user -> income // one user can have many sources of income
    public ICollection<Income> Incomes {get; set;} = [];

    // One-to-many user -> expense // one user can have many expenses
    public ICollection<Expense> Expenses {get; set;} = [];

    // One-to-many user -> budget // one user can have many budgets
    public ICollection<Budget> Budgets {get; set;} = [];

}