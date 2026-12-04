using System.ComponentModel.DataAnnotations;

namespace PersonalBudgetingAndFinanceApp.Models.DTOs;

// DTOs are used to transfer data between the API and clients.
// Defines the information accepted when creating
// or updating an income record.
public class IncomeDto
{
    // Income amount must be greater than zero.
    [Range(typeof(decimal), "0.01",
        "79228162514264337593543950335",
        ErrorMessage = "Income amount must be greater than zero.")]
    public decimal IncomeAmount { get; set; }

    // Income source is required.
    [Required(ErrorMessage = "Income source is required.")]
    public string IncomeSource { get; set; } = string.Empty;

    // Nullable DateOnly allows validation to detect missing dates.
    [Required(ErrorMessage = "Income date is required.")]
    public DateOnly? IncomeDate { get; set; }

    // Optional description of the income.
    public string? IncomeDescription { get; set; }
}

// Defines the information returned to the API client.
// UserId and navigation properties are intentionally excluded.
public record IncomeResponseDto(
    int IncomeId,
    decimal IncomeAmount,
    string IncomeSource,
    DateOnly IncomeDate,
    string? IncomeDescription
);