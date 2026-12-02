using System.Globalization;
using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Models.ViewModels;

namespace PersonalBudgetingAndFinanceApp.Services;

public class SpendingInsightsService
{
    private readonly ApplicationDbContext _context;

    // Transparent spending insight thresholds.
    public const decimal NearBudgetThreshold = 0.80m;
    public const decimal RisingSpendingThreshold = 25m;
    public const decimal MinimumSpendingIncrease = 25m;
    public const decimal HighSpendingShare = 40m;
    public const decimal MinimumHighSpending = 100m;

    public SpendingInsightsService(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<SpendingInsightsViewModel>
        GetInsightsAsync(
            string userId,
            DateOnly selectedMonth)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException(
                "A valid user ID is required.",
                nameof(userId));
        }

        DateOnly today = DateOnly.FromDateTime(
            DateTime.Today);

        DateOnly currentStart = new DateOnly(
            selectedMonth.Year,
            selectedMonth.Month,
            1);

        DateOnly currentEnd = currentStart.AddMonths(1);

        DateOnly previousStart =
            currentStart.AddMonths(-1);

        DateOnly previousEnd = currentStart;

        // Compare equivalent elapsed periods when the
        // selected month is still in progress.
        if (today >= currentStart &&
            today < currentEnd)
        {
            currentEnd = today.AddDays(1);

            int previousMonthDays =
                DateTime.DaysInMonth(
                    previousStart.Year,
                    previousStart.Month);

            int comparisonDays = Math.Min(
                today.Day,
                previousMonthDays);

            previousEnd = previousStart.AddDays(
                comparisonDays);
        }

        var model = new SpendingInsightsViewModel
        {
            SelectedMonth = currentStart
        };

        // Retrieve categories owned by the current user.
        var categories = await _context.Categories
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.CategoryName)
            .ToListAsync();

        var categoryIds = categories
            .Select(c => c.CategoryId)
            .ToList();

        // Retrieve expenses for both reporting periods.
        // Filter by user ownership and category ownership.
        var expenses = await _context.Expenses
            .AsNoTracking()
            .Where(e =>
                e.UserId == userId &&
                categoryIds.Contains(e.CategoryId) &&
                e.ExpenseDate >= previousStart &&
                e.ExpenseDate < currentEnd)
            .ToListAsync();

        var currentExpenses = expenses
            .Where(e =>
                e.ExpenseDate >= currentStart &&
                e.ExpenseDate < currentEnd)
            .ToList();

        var previousExpenses = expenses
            .Where(e =>
                e.ExpenseDate >= previousStart &&
                e.ExpenseDate < previousEnd)
            .ToList();

        model.HasCurrentData =
            currentExpenses.Any();

        model.HasPreviousData =
            previousExpenses.Any();

        model.TotalCurrentSpending =
            currentExpenses.Sum(e => e.ExpenseAmount);

        model.TotalPreviousSpending =
            previousExpenses.Sum(e => e.ExpenseAmount);

        // Existing Budget entity stores full month names.
        string monthName =
            CultureInfo.InvariantCulture
                .DateTimeFormat
                .GetMonthName(currentStart.Month);

        // Retrieve budget limits belonging to this user.
        var budgetCategories =
            await _context.BudgetCategories
                .AsNoTracking()
                .Where(bc =>
                    bc.Budget != null &&
                    bc.Budget.UserId == userId &&
                    bc.Budget.Month == monthName &&
                    bc.Budget.Year == currentStart.Year &&
                    categoryIds.Contains(bc.CategoryId))
                .ToListAsync();

        // Calculate totals in memory for SQLite decimal
        // compatibility.
        var currentTotals = currentExpenses
            .GroupBy(e => e.CategoryId)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(e => e.ExpenseAmount));

        var previousTotals = previousExpenses
            .GroupBy(e => e.CategoryId)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(e => e.ExpenseAmount));

        var budgetLimits = budgetCategories
            .GroupBy(bc => bc.CategoryId)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(bc => bc.BudgetAmount));

        foreach (var category in categories)
        {
            decimal currentSpending =
                currentTotals.GetValueOrDefault(
                    category.CategoryId);

            decimal previousSpending =
                previousTotals.GetValueOrDefault(
                    category.CategoryId);

            decimal? budgetLimit =
                budgetLimits.TryGetValue(
                    category.CategoryId,
                    out decimal limit)
                    ? limit
                    : null;

            // Ignore categories without expenses
            // or a configured budget.
            if (currentSpending == 0 &&
                previousSpending == 0 &&
                !budgetLimit.HasValue)
            {
                continue;
            }

            decimal spendingShare =
                model.TotalCurrentSpending > 0
                    ? currentSpending /
                        model.TotalCurrentSpending * 100
                    : 0;

            var categoryModel =
                new CategorySpendingInsightViewModel
                {
                    CategoryId = category.CategoryId,

                    CategoryName = category.CategoryName,

                    CurrentSpending = currentSpending,

                    PreviousSpending = previousSpending,

                    BudgetLimit = budgetLimit,

                    SpendingShare = spendingShare
                };

            model.Categories.Add(categoryModel);

            if (model.HasCurrentData)
            {
                model.Insights.AddRange(
                    EvaluateCategory(
                        categoryModel,
                        model.HasPreviousData));
            }
        }

        model.Categories = model.Categories
            .OrderByDescending(c => c.CurrentSpending)
            .ThenBy(c => c.CategoryName)
            .ToList();

        model.Insights = model.Insights
            .OrderBy(i => i.Severity switch
            {
                "danger" => 0,
                "warning" => 1,
                _ => 2
            })
            .ThenBy(i => i.CategoryName)
            .ToList();

        if (!model.HasCurrentData)
        {
            model.Message =
                "No expenses have been recorded for " +
                "the selected month. Add categorized " +
                "expenses to generate spending insights.";
        }
        else if (!model.HasPreviousData)
        {
            model.Message =
                "There is insufficient previous-period " +
                "expense history to identify spending " +
                "increases. Budget and high-spending " +
                "insights are still available.";
        }
        else if (!model.Insights.Any())
        {
            model.Message =
                "No spending concerns were identified " +
                "using the current spending insight rules.";
        }
        else
        {
            model.Message =
                "Review the following spending insights " +
                "to identify possible opportunities " +
                "to manage your expenses.";
        }

        return model;
    }

    // Evaluate a category using transparent rules.
    // Public and static so the rules can be unit tested
    // without requiring a database.
    public static List<SpendingInsightViewModel>
        EvaluateCategory(
            CategorySpendingInsightViewModel category,
            bool hasPreviousData)
    {
        var insights =
            new List<SpendingInsightViewModel>();

        decimal current = category.CurrentSpending;
        decimal previous = category.PreviousSpending;

        // Local helper for adding an insight.
        void AddInsight(
            string title,
            string explanation,
            string severity)
        {
            insights.Add(new SpendingInsightViewModel
            {
                CategoryName = category.CategoryName,
                Title = title,
                Explanation = explanation,
                Severity = severity
            });
        }

        // RULE 1: Over-budget spending.
        if (category.BudgetLimit.HasValue)
        {
            decimal limit = category.BudgetLimit.Value;

            if (current > limit)
            {
                decimal exceeded = current - limit;

                AddInsight(
                    "Over Budget",
                    $"You spent {current:C2} on " +
                    $"{category.CategoryName}, exceeding " +
                    $"your {limit:C2} budget by " +
                    $"{exceeded:C2}. Review this category " +
                    "for possible spending reductions.",
                    "danger");
            }

            // RULE 2: Approaching the budget limit.
            // Else-if prevents duplicate budget alerts.
            else if (limit > 0 &&
                     current >= limit * NearBudgetThreshold)
            {
                decimal percentage =
                    current / limit * 100;

                AddInsight(
                    "Approaching Budget",
                    $"You have used {percentage:F1}% " +
                    $"of your {limit:C2} budget for " +
                    $"{category.CategoryName}. " +
                    $"You have {limit - current:C2} " +
                    "remaining.",
                    "warning");
            }
        }

        // RULE 3: Rising spending.
        if (hasPreviousData && previous > 0)
        {
            decimal increase = current - previous;

            decimal percentageIncrease =
                increase / previous * 100;

            if (percentageIncrease >=
                    RisingSpendingThreshold &&
                increase >= MinimumSpendingIncrease)
            {
                AddInsight(
                    "Rising Spending",
                    $"Spending increased from " +
                    $"{previous:C2} to {current:C2}, " +
                    $"an increase of {increase:C2} " +
                    $"({percentageIncrease:F1}%). " +
                    "Review whether the increase was " +
                    "planned or necessary.",
                    "warning");
            }
        }

        // RULE 4: High category spending.
        if (current >= MinimumHighSpending &&
            category.SpendingShare >= HighSpendingShare)
        {
            AddInsight(
                "High Spending Category",
                $"{category.CategoryName} accounts for " +
                $"{category.SpendingShare:F1}% of your " +
                $"total spending, with {current:C2} " +
                "in recorded expenses. Review whether " +
                "any expenses could be reduced.",
                "info");
        }

        // RULE 5: New spending category.
        // Only evaluate when prior-period data exists.
        if (hasPreviousData &&
            previous == 0 &&
            current > 0)
        {
            AddInsight(
                "New Spending",
                $"You recorded {current:C2} in " +
                $"{category.CategoryName}, compared " +
                "with no recorded spending in this " +
                "category during the previous period.",
                "info");
        }

        return insights;
    }
}