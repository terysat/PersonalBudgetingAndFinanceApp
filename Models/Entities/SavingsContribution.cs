namespace PersonalBudgetingAndFinanceApp.Models.Entities;

// class that tracks user contributions toward savings goals
public class SavingsContribution
{
    // Primary key
    public int SavingsContributionId {get; set;}

    // Contribution description, optional
    public string ContributionDescription {get; set;} = string.Empty;

    // Contribution amount
    public decimal ContributionAmount {get; set;}

    // Contribution date
    public DateOnly ContributionDate {get; set;}

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // ---------- One-to-many ----------

    // SavingsGoal -> SavingsContribution
    // Foreign key to SavingsGoal
    public int SavingsGoalId {get; set;}
    // Navigation property
    public SavingsGoal? SavingsGoal {get; set;}
}

// If we have time, we can add a SavingsContributionScedule.cs to do recurring contributions