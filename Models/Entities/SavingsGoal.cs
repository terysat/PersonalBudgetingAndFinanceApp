namespace PersonalBudgetingAndFinanceApp.Models.Entities;

// class for user financial savings goals
public class SavingsGoal
{
    // Primary key
    public int SavingsGoalId {get; set;}

    // Goal name
    public string GoalName {get; set;} = string.Empty;

    // Goal amount
    public decimal GoalAmount {get; set;}

    // Target date
    public DateOnly TargetDate {get; set;}

    // Initial amount, optional
    public decimal InitialAmount {get; set;}

    // Optional description
    public string? GoalDescription {get; set;}

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // ---------- One-to-many ----------

    // User -> Income
    // Foreign key to ASP.NET Core Identity User
    public string UserId {get; set;} = string.Empty;
    // Navigation property
    public User? User {get; set;}

    // SavingsGoal -> SavingsContribution // one goal can have many contributions
    public ICollection<SavingsContribution> SavingsContributions {get; set;} = [];
    
}

// this will def. overcomplicate things, but we can add an interest rate if its in a savings accounts, CD, etc.