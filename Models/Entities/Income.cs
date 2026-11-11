namespace PersonalBudgetingAndFinanceApp.Models.Entities;

// class for user income
public class Income
{
    // Primary key
    public int IncomeId {get; set;}

    // Income amount
    public decimal IncomeAmount {get; set;}

    // Income source
    public string IncomeSource {get; set;} = string.Empty;

    // Date recieved
    public DateOnly IncomeDate {get; set;}
    
    // Optional description
    public string? IncomeDescription {get; set;}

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