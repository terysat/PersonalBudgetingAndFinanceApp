namespace PersonalBudgetingAndFinanceApp.Models.Entities;

public class Budget
{
    // Primary key
    public int BudgetId {get; set;}

    // Budget month
    public string Month {get; set;} = string.Empty;

    // Budget year
    // look up how to do a drop down box that automatically adds upcoming years, or just do a user input
    public int Year {get; set;}

    // Expected income
    public decimal BudgetIncome {get; set;}

    // Budget category
    public string BudgetCategory {get; set;} = string.Empty;

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // ---------- One-to-many ----------

    // User -> Budget
    // foreign key to user
    public int UserId {get; set;}
    // Navigation property
    public User? User {get; set;}

    // Budget -> BudgetCategory // one budget can have many budget categories
    // See many-to-many relationships below

    // ---------- Many-to-many ----------

    // Budget <--> Category // needs BudgetCategory as join entity // a Budget can have multiple Categories
    public ICollection<BudgetCategory> BudgetCategories {get; set;} = [];
}