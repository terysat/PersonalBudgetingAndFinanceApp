namespace PersonalBudgetingAndFinanceApp.Models;

// ViewModels are used to transfer data between the API and clients.
// ViewModel for displaying error information
public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
