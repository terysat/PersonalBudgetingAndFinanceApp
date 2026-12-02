using System.ComponentModel.DataAnnotations;

namespace PersonalBudgetingAndFinanceApp.Models.Entities;

// Tracks user contributions toward savings goals.
public class SavingsContribution : IValidatableObject
{
    // Primary key.
    public int SavingsContributionId { get; set; }

    // Optional contribution description.
    [Display(Name = "Description")]
    [StringLength(500)]
    public string ContributionDescription { get; set; }
        = string.Empty;

    // Contribution amount.
    [Display(Name = "Contribution Amount")]
    [Range(typeof(decimal), "0.01", "999999999999.99",
        ErrorMessage = "Contribution amount must be greater than zero.")]
    public decimal ContributionAmount { get; set; }

    // Contribution date.
    [Display(Name = "Contribution Date")]
    [DataType(DataType.Date)]
    public DateOnly ContributionDate { get; set; }

    // Foreign key to SavingsGoal.
    [Display(Name = "Savings Goal")]
    [Range(1, int.MaxValue,
        ErrorMessage = "Please select a savings goal.")]
    public int SavingsGoalId { get; set; }

    // Navigation property.
    public SavingsGoal? SavingsGoal { get; set; }

    // Additional validation.
    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (ContributionDate == default)
        {
            yield return new ValidationResult(
                "Please enter a valid contribution date.",
                new[] { nameof(ContributionDate) });
        }
        else if (ContributionDate >
                 DateOnly.FromDateTime(DateTime.Today))
        {
            yield return new ValidationResult(
                "Contribution date cannot be in the future.",
                new[] { nameof(ContributionDate) });
        }
    }
}