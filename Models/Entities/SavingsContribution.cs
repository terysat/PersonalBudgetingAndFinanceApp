namespace PersonalBudgetingAndFinanceApp.Models.Entities;

public class SavingsContribution
{
    // primary key
    public int ContributionId {get; set;}

    // contribution description, optional
    public string ContributionDescription {get; set;} = string.Empty;

    //  contribution amount
    public decimal ContributionAmount {get; set;}

    // contribution date
    public DateOnly ContributionDate {get; set;}

    // contribution frequency: one-time, weekly, biweekly, monthly, yearly
    public string RecurringFrequency {get; set;} = string.Empty;

    // recurring amount
    // not sure if we'll need this, or if we can just do a loop for it
    public decimal RecurringAmount {get; set;}

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    
}