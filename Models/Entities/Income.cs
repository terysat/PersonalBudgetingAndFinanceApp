namespace PersonalBudgetingAndFinanceApp.Models.Entities;

public class Income
{
    // primary key
    public int IncomeId {get; set;}

    // income amount
    public decimal IncomeAmount {get; set;}

    // income source
    public string IncomeSource {get; set;} = string.Empty;

    // date recieved
    public DateOnly IncomeDate {get; set;}
    
    // optional description
    public string? IncomeDescription {get; set;}

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // One-to-many user -> income
    // foreign key to user
    public int UserId {get; set;}

    // navigation property
    public User? User {get; set;}
}