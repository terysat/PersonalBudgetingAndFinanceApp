namespace PersonalBudgetingAndFinanceApp.Models.ViewModels;

// ViewModels are used to transfer data between the API and clients.
// ViewModel for displaying budget progress
public class BudgetProgressViewModel
{
    public int BudgetId {get; set;}
    public string BudgetName {get; set;} = string.Empty;
    public string Month {get; set;} = string.Empty;
    public int Year {get; set;}
    // Collection to hold the progress of each budget category
    public ICollection<BudgetCategoryProgressViewModel> CategoryProgress {get; set;} = [];
}