namespace PersonalBudgetingAndFinanceApp.Models.Entities;

public class Expense
{
    // Primary key
    public int ExpenseId {get; set;}

    // Expense amount
    public decimal ExpenseAmount {get; set;}

    // Expense category
    public string ExpenseCategory {get; set;} = string.Empty;

    // Date recieved
    public DateOnly ExpenseDate {get; set;}
    
    // Optional description
    public string? ExpenseDescription {get; set;}

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // ---------- One-to-many ----------

    // User -> Expense
    // foreign key to user
    public int UserId {get; set;}
    // Navigation property
    public User? User {get; set;}

}