using System.ComponentModel.DataAnnotations;

namespace PersonalBudgetingAndFinanceApp.Models.DTOs;

// DTOs are used to transfer data between the API and clients.
// Defines the information accepted when creating
// or updating a savings goal.
public class SavingsGoalDto
{
    // Every savings goal must have a name.
    [Required(ErrorMessage = "Goal name is required.")]
    [StringLength(100)]
    public string GoalName { get; set; } = string.Empty;

    // The target savings amount must be greater than zero.
    [Range(typeof(decimal), "0.01", "999999999999.99",
        ErrorMessage = "Please enter a valid goal amount greater than zero.")]
    public decimal GoalAmount { get; set; }

    // The starting savings amount cannot be negative.
    [Range(typeof(decimal), "0", "999999999999.99",
        ErrorMessage = "Please enter a valid, nonnegative initial amount.")]
    public decimal InitialAmount { get; set; }

    // A target completion date is required.
    [Required(ErrorMessage = "Target date is required.")]
    public DateOnly? TargetDate { get; set; }

    // Optional description of the savings goal.
    [StringLength(500)]
    public string? GoalDescription { get; set; }
}

// Defines the savings goal information returned by the API.
// Ownership and navigation properties are not exposed.
public record SavingsGoalResponseDto(
    int SavingsGoalId,
    string GoalName,
    decimal GoalAmount,
    decimal InitialAmount,
    DateOnly TargetDate,
    string? GoalDescription
);