using System.ComponentModel.DataAnnotations;

namespace PersonalBudgetingAndFinanceApp.Models.ViewModels;

// ViewModel for editing a user's profile
public class EditUserViewModel
{
    // First name
    [Required]
    [StringLength(128)]
    public string FirstName { get; set; } = string.Empty;

    // Middle name, can be null
    [StringLength(128)]
    public string? MiddleName { get; set; }

    // Last name
    [Required]
    [StringLength(128)]
    public string LastName { get; set; } = string.Empty;
}
