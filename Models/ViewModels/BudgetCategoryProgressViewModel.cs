namespace PersonalBudgetingAndFinanceApp.Models.ViewModels;

// ViewModels are used to transfer data between the API and clients.
// ViewModel for displaying budget category spending progress
public class BudgetCategoryProgressViewModel
{
    public string CategoryName { get; set; } = string.Empty;
    public decimal BudgetAmount { get; set; }
    public decimal ActualSpent { get; set; }
    public decimal Remaining { get; set; }
    public decimal Percentage { get; set; }
}