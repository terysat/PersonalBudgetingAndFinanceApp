namespace PersonalBudgetingAndFinanceApp.Models.Entities;

// class for user budgets
public class Budget
{
    // Primary key
    public int BudgetId {get; set;}

    // Budget name
    public string BudgetName {get; set;} = string.Empty;

    // Budget month
    public string Month {get; set;} = string.Empty;

    // Budget year
    // look up how to do a drop down box that automatically adds upcoming years, or just do a user input
    public int Year {get; set;}

    // Expected income
    public decimal ExpectedIncome {get; set;}

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // ---------- One-to-many ----------

    // User -> Budget
    // Foreign key to ASP.NET Core Identity User
    public string UserId {get; set;} = string.Empty;
    // Navigation property
    public User? User {get; set;}

    // [one-to-many] Budget -> BudgetCategory // one budget can have many budget categories

    // [many-to-many] Budget <--> Category // needs BudgetCategory as join entity // a Budget can have multiple Categories
    public ICollection<BudgetCategory> BudgetCategories {get; set;} = [];
}