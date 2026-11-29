using System.ComponentModel.DataAnnotations;

namespace PersonalBudgetingAndFinanceApp.Models.ViewModels;

// ViewModel for receiving budget information from the REST API
public class BudgetApiRequestViewModel
{
    [Required]
    [StringLength(100)]
    public string BudgetName { get; set; } = string.Empty;

    [Required]
    public string Month { get; set; } = string.Empty;

    [Range(2000, 2100)]
    public int Year { get; set; }

    [Range(typeof(decimal), "0", "999999999.99")]
    public decimal ExpectedIncome { get; set; }
}