namespace PersonalBudgetingAndFinanceApp.Models.ViewModels;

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

public class SpendingInsightViewModel
{
    public string CategoryName { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Explanation { get; set; } = string.Empty;

    public string Severity { get; set; } = "info";
}