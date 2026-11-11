namespace PersonalBudgetingAndFinanceApp.Models.Entities;

public class BudgetCategory
{
    // Primary key
    public int BudgetCategoryId {get; set;}

    // Category name
    public string BudgetCategoryName {get; set;} = string.Empty;

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // ---------- One-to-many ----------

    // Category -> BudgetCategory
    // Foreign key to Category
    public int CategoryId {get; set;}
    // Navigation property
    public Category? Category {get; set;}

}

// ********** NEED TO FINISH!!!! **************