namespace PersonalBudgetingAndFinanceApp.Models.Entities;

public class Budget
{
    // primary key
    public int BudgetId {get; set;}

    // budget month
    public string Month {get; set;} = string.Empty;

    // budget year
    // look up how to do a drop down box that automatically adds upcoming years, or just do a user input
    public int Year {get; set;}

    // expected income
    public decimal BudgetIncome {get; set;}

    // budget category
    public string BudgetCategory {get; set;} = string.Empty;

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // One-to-many user -> budget
    // foreign key to user
    public int UserId {get; set;}

    // navigation property
    public User? User {get; set;}
}