namespace PersonalBudgetingAndFinanceApp.Models.Entities;

public class SavingsContribution
{
    // Primary key
    public int ContributionId {get; set;}

    // Contribution description, optional
    public string ContributionDescription {get; set;} = string.Empty;

    // Contribution amount
    public decimal ContributionAmount {get; set;}

    // Contribution date
    public DateOnly ContributionDate {get; set;}

    // Contribution frequency: one-time, weekly, biweekly, monthly, yearly
    public string RecurringFrequency {get; set;} = string.Empty;

    // Recurring amount
    // not sure if we'll need this, or if we can just do a loop for it
    public decimal RecurringAmount {get; set;}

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