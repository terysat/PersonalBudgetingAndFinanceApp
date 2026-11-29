
using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Models.ViewModels;

namespace PersonalBudgetingAndFinanceApp.Services;

// Generates financial summaries using existing
// income, expense, and category records.
public class SpendingSummaryService
    : ISpendingSummaryService
{
    // Database context used to retrieve financial records.
    private readonly ApplicationDbContext _context;

    // Constructor receives the database context
    // through dependency injection.
    public SpendingSummaryService(
        ApplicationDbContext context)
    {
        _context = context;
    }

    /* ==========================================
                GENERATE FINANCIAL SUMMARY
       ========================================== */

    public async Task<SpendingSummaryViewModel> GetSummaryAsync(
        string userId,
        DateOnly startDate,
        DateOnly endDate,
        string period)
    {
        // Reject requests without a valid user identifier.
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException(
                "A valid user ID is required.");
        }

        // Ensure the selected date range is valid.
        if (startDate > endDate)
        {
            throw new ArgumentException(
                "Start date cannot be after end date.");
        }

        // Limit reports to approximately ten years.
        if (endDate.DayNumber - startDate.DayNumber > 3653)
        {
            throw new ArgumentException(
                "The reporting range cannot exceed 3654 days.");
        }

        // Normalize the selected reporting period.
        period = period.Trim().ToLowerInvariant();

        // Reject unsupported reporting intervals.
        if (period is not
            ("daily" or "weekly" or "monthly" or "yearly"))
        {
            throw new ArgumentException(
                "Invalid reporting period.");
        }

        /* ==========================================
                     RETRIEVE INCOME
           ========================================== */

        // Retrieve only income records belonging
        // to the authenticated user.
        //
        // Both start and end dates are inclusive.
        var incomes = await _context.Incomes
            .AsNoTracking()
            .Where(i =>
                i.UserId == userId &&
                i.IncomeDate >= startDate &&
                i.IncomeDate <= endDate)
            .Select(i => new
            {
                i.IncomeAmount,
                i.IncomeDate,
                i.IncomeSource
            })
            .ToListAsync();

        /* ==========================================
                     RETRIEVE EXPENSES
           ========================================== */

        // Retrieve expenses belonging to the current user.
        //
        // Category names are included only when the
        // associated category also belongs to the user.
        var expenses = await _context.Expenses
            .AsNoTracking()
            .Where(e =>
                e.UserId == userId &&
                e.ExpenseDate >= startDate &&
                e.ExpenseDate <= endDate)
            .Select(e => new
            {
                e.ExpenseAmount,
                e.ExpenseDate,

                CategoryId =
                    e.Category != null &&
                    e.Category.UserId == userId
                        ? e.CategoryId
                        : 0,

                CategoryName =
                    e.Category != null &&
                    e.Category.UserId == userId
                        ? e.Category.CategoryName
                        : "Uncategorized"
            })
            .ToListAsync();

        /* ==========================================
                    CALCULATE TOTALS
           ========================================== */

        // Calculate decimal totals in memory.
        //
        // This avoids SQLite decimal aggregation
        // compatibility issues.
        decimal totalIncome = incomes
            .Sum(i => i.IncomeAmount);

        decimal totalExpenses = expenses
            .Sum(e => e.ExpenseAmount);

        // Initialize the financial summary ViewModel.
        var summary = new SpendingSummaryViewModel
        {
            StartDate = startDate,
            EndDate = endDate,
            Period = period,

            TotalIncome = totalIncome,
            TotalExpenses = totalExpenses,

            IncomeCount = incomes.Count,
            ExpenseCount = expenses.Count
        };

        /* ==========================================
                   GROUP EXPENSES BY CATEGORY
           ========================================== */

        summary.CategorySummaries = expenses

            // Group by category ID and category name.
            .GroupBy(e => new
            {
                e.CategoryId,
                e.CategoryName
            })

            // Calculate totals for each category.
            .Select(group =>
            {
                decimal categoryTotal = group
                    .Sum(e => e.ExpenseAmount);

                return new CategorySummaryViewModel
                {
                    CategoryId =
                        group.Key.CategoryId,

                    CategoryName =
                        group.Key.CategoryName,

                    TotalAmount = categoryTotal,

                    TransactionCount = group.Count(),

                    // Prevent division by zero.
                    Percentage = totalExpenses > 0
                        ? Math.Round(
                            categoryTotal /
                            totalExpenses * 100m, 2)
                        : 0m
                };
            })

            // Display the largest spending categories first.
            .OrderByDescending(c => c.TotalAmount)
            .ThenBy(c => c.CategoryName)
            .ToList();

        /* ==========================================
                   GROUP INCOME BY SOURCE
           ========================================== */

        summary.IncomeSources = incomes

            // Group income records by their source.
            // Ignore differences in letter capitalization.
            .GroupBy(
                i => string.IsNullOrWhiteSpace(i.IncomeSource)
                    ? "Unknown Source"
                    : i.IncomeSource.Trim(),
                StringComparer.OrdinalIgnoreCase)

            .Select(group =>
                new IncomeSourceSummaryViewModel
                {
                    IncomeSource = group.Key,

                    TotalAmount = group.Sum(
                        i => i.IncomeAmount),

                    TransactionCount = group.Count()
                })

            .OrderByDescending(i => i.TotalAmount)
            .ThenBy(i => i.IncomeSource)
            .ToList();

        /* ==========================================
                  GROUP INCOME BY TIME PERIOD
           ========================================== */

        var incomeByPeriod = incomes

            .GroupBy(i =>
                GetPeriodStart(i.IncomeDate, period))

            .ToDictionary(
                group => group.Key,
                group => group.Sum(
                    i => i.IncomeAmount));

        /* ==========================================
                  GROUP EXPENSES BY TIME PERIOD
           ========================================== */

        var expensesByPeriod = expenses

            .GroupBy(e =>
                GetPeriodStart(e.ExpenseDate, period))

            .ToDictionary(
                group => group.Key,
                group => group.Sum(
                    e => e.ExpenseAmount));

        /* ==========================================
                   BUILD COMPLETE TIME SERIES
           ========================================== */

        // Include every interval in the selected date range.
        // Intervals without transactions display zero.
        //
        // This prevents missing dates in financial charts.
        DateOnly currentPeriod =
            GetPeriodStart(startDate, period);

        DateOnly finalPeriod =
            GetPeriodStart(endDate, period);

        while (currentPeriod <= finalPeriod)
        {
            // Retrieve income for this reporting interval.
            incomeByPeriod.TryGetValue(
                currentPeriod,
                out decimal periodIncome);

            // Retrieve expenses for this reporting interval.
            expensesByPeriod.TryGetValue(
                currentPeriod,
                out decimal periodExpenses);

            summary.PeriodSummaries.Add(
                new PeriodSummaryViewModel
                {
                    PeriodStart = currentPeriod,

                    PeriodLabel = GetPeriodLabel(
                        currentPeriod, period),

                    TotalIncome = periodIncome,

                    TotalExpenses = periodExpenses
                });

            // Stop before advancing beyond the final interval.
            if (currentPeriod == finalPeriod)
            {
                break;
            }

            // Advance to the next reporting interval.
            currentPeriod = GetNextPeriod(
                currentPeriod, period);
        }

        // Return the completed financial report.
        return summary;
    }

    /* ==========================================
                 DETERMINE PERIOD START
       ========================================== */

    private static DateOnly GetPeriodStart(
        DateOnly date,
        string period)
    {
        return period switch
        {
            // Each individual calendar day.
            "daily" => date,

            // Each calendar week beginning on Monday.
            "weekly" => date.AddDays(
                -(((int)date.DayOfWeek + 6) % 7)),

            // First day of each calendar month.
            "monthly" => new DateOnly(
                date.Year, date.Month, 1),

            // First day of each calendar year.
            "yearly" => new DateOnly(
                date.Year, 1, 1),

            _ => throw new ArgumentException(
                "Invalid reporting period.")
        };
    }

    /* ==========================================
                 ADVANCE TO NEXT PERIOD
       ========================================== */

    private static DateOnly GetNextPeriod(
        DateOnly date,
        string period)
    {
        return period switch
        {
            "daily" => date.AddDays(1),

            "weekly" => date.AddDays(7),

            "monthly" => date.AddMonths(1),

            "yearly" => date.AddYears(1),

            _ => throw new ArgumentException(
                "Invalid reporting period.")
        };
    }

    /* ==========================================
                  FORMAT PERIOD LABELS
       ========================================== */

    private static string GetPeriodLabel(
        DateOnly date,
        string period)
    {
        return period switch
        {
            "daily" => date.ToString("MMM dd, yyyy"),

            "weekly" => "Week of " +
                date.ToString("MMM dd, yyyy"),

            "monthly" => date.ToString("MMM yyyy"),

            "yearly" => date.ToString("yyyy"),

            _ => date.ToString("yyyy-MM-dd")
        };
    }
}
