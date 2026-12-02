using System.ComponentModel.DataAnnotations;

namespace PersonalBudgetingAndFinanceApp.Models.Entities;

// class for user financial savings goals
public class SavingsGoal : IValidatableObject
{
    // Primary key
    public int SavingsGoalId {get; set;}

    // Goal name
    [Required(ErrorMessage = "Please enter a goal name.")]
    [StringLength(100)]
    public string GoalName { get; set; } = string.Empty;

    // Goal amount
    [Range(typeof(decimal), "0.01", "999999999999.99",
        ErrorMessage = "Please enter a valid goal amount greater than zero.")]
    public decimal GoalAmount { get; set; }

    // Target date
    public DateOnly TargetDate { get; set; }

    // Initial amount, optional
    [Range(typeof(decimal), "0", "999999999999.99",
        ErrorMessage = "Please enter a valid, nonnegative initial amount.")]
    public decimal InitialAmount { get; set; }

    // Optional description
    [StringLength(500)]
    public string? GoalDescription { get; set; }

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

    /* ----------------------------------
                VALIDATION
    ------------------------------------- */

    // Validate the savings goal information
    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        // Ensure a valid target date was provided
        if (TargetDate == default)
        {
            yield return new ValidationResult(
                "Please enter a valid target date.",
                new[] { nameof(TargetDate) });
        }
    }
    
}