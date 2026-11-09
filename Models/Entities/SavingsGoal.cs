namespace PersonalBudgetingAndFinanceApp.Models.Entities;

public class SavingsGoal
{
    // primary key
    public int SavingsId {get; set;}

    // goal name
    public string GoalName {get; set;} = string.Empty;

    // goal amount
    public decimal GoalAmount {get; set;}

    // target date
    public DateOnly TargetDate {get; set;}

    // initial amount, optional
    public decimal InitialAmount {get; set;}

    /* ----------------------------------
                Relationships
    ------------------------------------- */
    
}

// this will def. overcomplicate things, but we can add an interest rate if its in a savings accounts, CD, etc.