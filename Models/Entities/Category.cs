namespace PersonalBudgetingAndFinanceApp.Models.Entities;

public class Category
{
    // Primary key
    public int CategoryId {get; set;}

    // Category name
    public string CategoryName {get; set;} = string.Empty;

    // Budget Amount
    public decimal BudgetAmount {get; set;}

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
    
    // Category -> BudgetCategories // Categories can be used for many budget categories
    // See many-to-many relationships below
    
    // ---------- Many-to-many ----------

    // Budget <--> Category // needs BudgetCategory as join entity // a Budget can have multiple Categories
    public ICollection<BudgetCategory> BudgetCategories {get; set;} = [];
}


// Can't think of anything else that would go here....
// hmm.... I wonder if we might need an ExpenseCategory.cs and a BudgetCategory.cs