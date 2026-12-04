namespace PersonalBudgetingAndFinanceApp.Models.ViewModels;

// ViewModels are used to transfer data between the API and clients.
// ViewModel for displaying spending insights for a specific month
// This ViewModel is not a database entity.
public class SpendingInsightsViewModel
{
    public DateOnly SelectedMonth { get; set; }

    public decimal TotalCurrentSpending { get; set; }

    public decimal TotalPreviousSpending { get; set; }

    public bool HasCurrentData { get; set; }

    public bool HasPreviousData { get; set; }

    public string Message { get; set; } = string.Empty;

    public List<CategorySpendingInsightViewModel> Categories
    { get; set; } = new();

    public List<SpendingInsightViewModel> Insights
    { get; set; } = new();
}

// ViewModel for displaying spending insights for a specific category
public class CategorySpendingInsightViewModel
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public decimal CurrentSpending { get; set; }

    public decimal PreviousSpending { get; set; }

    public decimal? BudgetLimit { get; set; }

    public decimal SpendingDifference =>
        CurrentSpending - PreviousSpending;

    public decimal? PercentageChange =>
        PreviousSpending > 0
            ? SpendingDifference / PreviousSpending * 100
            : null;

    public decimal? BudgetPercentage =>
        BudgetLimit.HasValue && BudgetLimit.Value > 0
            ? CurrentSpending / BudgetLimit.Value * 100
            : null;

    public decimal SpendingShare { get; set; }
}

// ViewModel for displaying a single spending insight
public class SpendingInsightViewModel
{
    public string CategoryName { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Explanation { get; set; } = string.Empty;

    public string Severity { get; set; } = "info";
}