namespace PersonalBudgetingAndFinanceApp.Models.Entities;

// class for expense and budget categories
public class Category
{
    // Primary key
    public int CategoryId {get; set;}

    // Category name
    public string CategoryName {get; set;} = string.Empty;

    // Optional description
    public string? CategoryDescription {get; set;}

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // ---------- One-to-many ----------

    // User -> Income
    // Foreign key to User
    public int UserId {get; set;}
    // Navigation property
    public User? User {get; set;}

    // Category -> Expense // Categories can be used for many expenses
    public ICollection<Expense> Expenses {get; set;} = [];
    
    // [one-to-many] Category -> BudgetCategories // Categories can be used for many budget categories
    // [many-to-many] Budget <--> Category // needs BudgetCategory as join entity // a Budget can have multiple Categories
    public ICollection<BudgetCategory> BudgetCategories {get; set;} = [];
}