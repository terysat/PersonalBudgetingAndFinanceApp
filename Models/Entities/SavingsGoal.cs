namespace PersonalBudgetingAndFinanceApp.Models.Entities;

public class SavingsGoal
{
    // Primary key
    public int SavingsId {get; set;}

    // Goal name
    public string GoalName {get; set;} = string.Empty;

    // Goal amount
    public decimal GoalAmount {get; set;}

    // Target date
    public DateOnly TargetDate {get; set;}

    // Initial amount, optional
    public decimal InitialAmount {get; set;}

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

// this will def. overcomplicate things, but we can add an interest rate if its in a savings accounts, CD, etc.