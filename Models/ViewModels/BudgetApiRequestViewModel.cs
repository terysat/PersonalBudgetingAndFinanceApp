using System.ComponentModel.DataAnnotations;

namespace PersonalBudgetingAndFinanceApp.Models.ViewModels;

// ViewModels are used to transfer data between the API and clients.
// ViewModel for receiving budget information from the REST API
public class BudgetApiRequestViewModel
{
    // Budget month
    [Required]
    public string Month { get; set; } = string.Empty;

    // Budget year
    [Range(2000, 2100)]
    public int Year { get; set; }

    // Expected income
    [Range(typeof(decimal), "0", "999999999.99")]
    public decimal ExpectedIncome { get; set; }
}