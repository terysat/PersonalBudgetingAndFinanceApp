
namespace PersonalBudgetingAndFinanceApp.Models.ViewModels;

// Represents the calculated progress of an individual savings goal.
// This ViewModel is not a database entity.
// Calculated values are generated from existing financial records.
public class SavingsProgressViewModel
{
    // Unique identifier of the savings goal.
    public int SavingsGoalId { get; set; }

    // Name of the savings goal.
    public string GoalName { get; set; } = string.Empty;

    // Optional description of the savings goal.
    public string? GoalDescription { get; set; }

    // Total amount the user wants to save.
    public decimal GoalAmount { get; set; }

    // Amount already saved when the goal was created.
    public decimal InitialAmount { get; set; }

    // Date by which the user wants to complete the goal.
    public DateOnly TargetDate { get; set; }

    // Total amount contributed after the goal was created.
    public decimal TotalContributed { get; set; }

    // Number of contributions associated with the goal.
    public int ContributionCount { get; set; }

    // Contains the individual contribution records.
    // An empty list prevents null-reference errors.
    public List<SavingsContributionViewModel> Contributions
        { get; set; } = new();

    /* ==========================================
                PROGRESS CALCULATIONS
       ========================================== */

    // Calculates the total amount saved.
    // Initial savings are included exactly once.
    public decimal TotalSaved =>
        InitialAmount + TotalContributed;

    // Calculates the amount remaining toward the goal.
    // Math.Max prevents a negative remaining balance
    // when the user exceeds the target amount.
    public decimal RemainingAmount =>
        Math.Max(0m, GoalAmount - TotalSaved);

    // Determines whether the target amount is valid.
    // Protects against division by zero.
    public bool HasValidTarget =>
        GoalAmount > 0m;

    // Calculates the actual percentage completed.
    // A completed goal may exceed 100 percent.
    public decimal PercentComplete =>
        HasValidTarget
            ? Math.Round(
                (TotalSaved / GoalAmount) * 100m,
                2,
                MidpointRounding.AwayFromZero)
            : 0m;

    // Limits the visual progress bar to between 0 and 100.
    // The actual percentage remains available separately.
    public decimal ProgressBarPercent =>
        Math.Clamp(PercentComplete, 0m, 100m);

    // Determines whether the savings goal has been completed.
    public bool IsCompleted =>
        HasValidTarget && TotalSaved >= GoalAmount;

    // Calculates the amount saved beyond the target.
    public decimal ExcessAmount =>
        HasValidTarget
            ? Math.Max(0m, TotalSaved - GoalAmount)
            : 0m;

    // Determines whether the goal has contribution records.
    public bool HasContributions =>
        ContributionCount > 0;

    // Returns a readable status for the savings goal.
    public string Status
    {
        get
        {
            // Invalid targets cannot be used for calculations.
            if (!HasValidTarget)
            {
                return "Invalid Target";
            }

            // The target amount has been reached or exceeded.
            if (IsCompleted)
            {
                return "Completed";
            }

            // No money has been saved toward the goal.
            if (TotalSaved <= 0m)
            {
                return "Not Started";
            }

            // Some money has been saved,
            // but the target has not yet been reached.
            return "In Progress";
        }
    }
}

// Represents an individual contribution displayed
// on the savings progress details page.
public class SavingsContributionViewModel
{
    // Unique identifier of the contribution.
    public int SavingsContributionId { get; set; }

    // Amount contributed toward the savings goal.
    public decimal ContributionAmount { get; set; }

    // Date the contribution was made.
    public DateOnly ContributionDate { get; set; }

    // Optional description of the contribution.
    public string ContributionDescription
        { get; set; } = string.Empty;
}
