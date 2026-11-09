namespace PersonalBudgetingAndFinanceApp.Models.Entities;

public class Category
{
    // primary key
    public int CategoryId {get; set;}

    // category name
    public string CategoryName {get; set;} = string.Empty;

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    
}


// Can't think of anything else that would go here....
// hmm.... I wonder if we might need an ExpenseCategory.cs and a BudgetCategory.cs