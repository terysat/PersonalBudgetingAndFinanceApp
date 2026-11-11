namespace PersonalBudgetingAndFinanceApp.Models.Entities;

public class Category
{
    // Primary key
    public int CategoryId {get; set;}

    // Category name
    public string CategoryName {get; set;} = string.Empty;

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // ---------- One-to-many ----------

    // User -> Income
    // foreign key to user
    public int UserId {get; set;}
    // Navigation property
    public User? User {get; set;}

    
}


// Can't think of anything else that would go here....
// hmm.... I wonder if we might need an ExpenseCategory.cs and a BudgetCategory.cs