using System.ComponentModel.DataAnnotations;

namespace PersonalBudgetingAndFinanceApp.Models.DTOs;

// DTOs are used to transfer data between the API and clients.
// Defines the information accepted when creating
// or updating a savings contribution.
public class SavingsContributionDto
{
    // Identifies the savings goal receiving the contribution.
    [Range(1, int.MaxValue,
        ErrorMessage = "A valid savings goal ID is required.")]
    public int SavingsGoalId { get; set; }

    // The contribution amount must be greater than zero.
    [Range(typeof(decimal), "0.01",
        "79228162514264337593543950335",
        ErrorMessage = "Contribution amount must be greater than zero.")]
    public decimal ContributionAmount { get; set; }

    // A contribution date is required.
    [Required(ErrorMessage = "Contribution date is required.")]
    public DateOnly? ContributionDate { get; set; }

    // Optional description of the contribution.
    public string? ContributionDescription { get; set; }
}

// Defines the contribution information returned by the API.
public record SavingsContributionResponseDto(
    int SavingsContributionId,
    int SavingsGoalId,
    decimal ContributionAmount,
    DateOnly ContributionDate,
    string ContributionDescription
);