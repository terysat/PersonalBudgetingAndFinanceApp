namespace PersonalBudgetingAndFinanceApp.Models.Entities;

// Class for user expenses
public class Expense
{
    // Primary key
    public int ExpenseId {get; set;}

    // Expense amount
    public decimal ExpenseAmount {get; set;}

    // // Expense category
    // public string ExpenseCategory {get; set;} = string.Empty;

    // Date recieved
    public DateOnly ExpenseDate {get; set;}
    
    // Optional description
    public string? ExpenseDescription {get; set;}

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // ---------- One-to-many ----------

    // User -> Expense
    // Foreign key to ASP.NET Core Identity User
    public string UserId {get; set;} = string.Empty;
    // Navigation property
    public User? User {get; set;}

    // Category -> Expense
    // Foreign key to Category
    public int CategoryId {get; set;}
    // Navigation property
    public Category? Category {get; set;}

}