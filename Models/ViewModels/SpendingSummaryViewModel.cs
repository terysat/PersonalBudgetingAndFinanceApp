
namespace PersonalBudgetingAndFinanceApp.Models.ViewModels;

// ViewModels are used to transfer data between the API and clients.
// Represents the complete spending summary dashboard.
// This ViewModel is not stored in the database.
// All financial values are calculated from existing records.
public class SpendingSummaryViewModel
{
    // Beginning of the selected reporting period.
    public DateOnly StartDate { get; set; }

    // End of the selected reporting period.
    public DateOnly EndDate { get; set; }

    // Determines how financial records are grouped.
    // Supported values: daily, weekly, monthly, yearly.
    public string Period { get; set; } = "monthly";

    // Total income within the selected date range.
    public decimal TotalIncome { get; set; }

    // Total expenses within the selected date range.
    public decimal TotalExpenses { get; set; }

    // Number of income records included in the report.
    public int IncomeCount { get; set; }

    // Number of expense records included in the report.
    public int ExpenseCount { get; set; }

    // Calculates the net financial balance.
    public decimal NetBalance =>
        TotalIncome - TotalExpenses;

    // Calculates the percentage of income remaining
    // after expenses have been deducted.
    //
    // Prevents division by zero when income is zero.
    public decimal SavingsRate =>
        TotalIncome > 0
            ? Math.Round(
                NetBalance / TotalIncome * 100m, 2)
            : 0m;

    // Determines whether a savings rate can be calculated.
    public bool HasSavingsRate =>
        TotalIncome > 0;

    // Determines whether the report contains records.
    public bool HasData =>
        IncomeCount > 0 || ExpenseCount > 0;

    // Expense totals grouped by category.
    public List<CategorySummaryViewModel> CategorySummaries
        { get; set; } = new();

    // Income totals grouped by income source.
    public List<IncomeSourceSummaryViewModel> IncomeSources
        { get; set; } = new();

    // Income and expense totals grouped by time period.
    public List<PeriodSummaryViewModel> PeriodSummaries
        { get; set; } = new();
}

// Represents spending totals for one expense category.
public class CategorySummaryViewModel
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public int TransactionCount { get; set; }

    public decimal Percentage { get; set; }
}

// Represents income totals for one income source.
public class IncomeSourceSummaryViewModel
{
    public string IncomeSource { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public int TransactionCount { get; set; }
}

// Represents income and expenses for one time interval.
public class PeriodSummaryViewModel
{
    // Beginning of the grouped reporting interval.
    public DateOnly PeriodStart { get; set; }

    // Readable label displayed in charts and tables.
    public string PeriodLabel { get; set; } = string.Empty;

    public decimal TotalIncome { get; set; }

    public decimal TotalExpenses { get; set; }

    // Calculates the balance for this interval.
    public decimal NetBalance =>
        TotalIncome - TotalExpenses;
}
