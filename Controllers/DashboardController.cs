using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalBudgetingAndFinanceApp.Services;
using PersonalBudgetingAndFinanceApp.Models.ViewModels;

namespace PersonalBudgetingAndFinanceApp.Controllers;

// Controller for displaying the user's financial dashboard
// [Authorize] ensures that only authenticated users can access the dashboard
[Authorize]
public class DashboardController : Controller
{
    // Dependency injection of repositories
    private readonly IUserRepository _userRepo;
    private readonly IBudgetRepository _budgetRepo;

    // Constructor for DashboardController
    public DashboardController(
        IUserRepository userRepo,
        IBudgetRepository budgetRepo)
    {
        _userRepo = userRepo;
        _budgetRepo = budgetRepo;
    }

    /* ----------------------------------------
                        INDEX
    ------------------------------------------- */

    // Index - display the logged-in user's financial dashboard
    public async Task<IActionResult> Index(int? month, int? year)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // Ensure the user is authenticated
        if (userId is null)
        {
            return Challenge();
        }

        // Retrieve the user and their related financial records
        var user = await _userRepo.ReadAsync(userId);

        // Make sure the user exists
        if (user is null)
        {
            return NotFound();
        }


        /* ----------------------------------------
                MONTH AND YEAR FILTER
        ------------------------------------------- */

        // Default to the current month and year
        int selectedMonth = month ?? DateTime.Today.Month;
        int selectedYear = year ?? DateTime.Today.Year;

        // Validate the selected month
        if (selectedMonth < 1 || selectedMonth > 12)
        {
            selectedMonth = DateTime.Today.Month;
        }

        // Validate the selected year
        if (selectedYear < 2000 || selectedYear > 2100)
        {
            selectedYear = DateTime.Today.Year;
        }

        // Convert the selected month number to its name
        string monthName = CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(selectedMonth);


        /* ----------------------------------------
                FILTER INCOME AND EXPENSES
        ------------------------------------------- */

        // Retrieve income for the selected month and year
        var monthlyIncome = user.Incomes
            .Where(i =>
                i.IncomeDate.Month == selectedMonth &&
                i.IncomeDate.Year == selectedYear)
            .ToList();

        // Retrieve expenses for the selected month and year
        var monthlyExpenses = user.Expenses
            .Where(e =>
                e.ExpenseDate.Month == selectedMonth &&
                e.ExpenseDate.Year == selectedYear)
            .ToList();


        /* ----------------------------------------
                    MONTHLY BUDGET
        ------------------------------------------- */

        // Find the user's budget for the selected period
        var selectedBudget = user.Budgets
            .FirstOrDefault(b =>
                b.Month == monthName &&
                b.Year == selectedYear);

        // Retrieve the budget with its related budget categories
        var currentBudget = selectedBudget is null
            ? null
            : await _budgetRepo.ReadAsync(selectedBudget.BudgetId);

        // Calculate the total amount allocated to budget categories
        decimal totalBudgeted = currentBudget?.BudgetCategories.Sum(bc => bc.BudgetAmount) ?? 0;


        /* ----------------------------------------
                    DASHBOARD VIEWMODEL
        ------------------------------------------- */

        // Create the ViewModel with the dashboard information
        var dashboard = new DashboardViewModel
        {
            FirstName = user.FirstName,

            SelectedMonth = selectedMonth,
            SelectedYear = selectedYear,

            // Financial overview
            TotalIncome = monthlyIncome.Sum(i => i.IncomeAmount),
            TotalExpenses = monthlyExpenses.Sum(e => e.ExpenseAmount),

            // Budget overview
            CurrentBudget = currentBudget,
            TotalBudgeted = totalBudgeted,

            // Retrieve the five most recent income records
            RecentIncome = monthlyIncome
                .OrderByDescending(i => i.IncomeDate)
                .ThenByDescending(i => i.IncomeId)
                .Take(5)
                .ToList(),

            // Retrieve the five most recent expense records
            RecentExpenses = monthlyExpenses
                .OrderByDescending(e => e.ExpenseDate)
                .ThenByDescending(e => e.ExpenseId)
                .Take(5)
                .ToList(),

            // Retrieve the user's savings goals
            SavingsGoals = user.SavingsGoals.ToList()
        };


        /* ----------------------------------------
                CATEGORY SPENDING BREAKDOWN
        ------------------------------------------- */

        // Loop through the user's expense categories
        foreach (var category in user.Categories)
        {
            // Retrieve monthly expenses associated with this category
            var categoryExpenses = monthlyExpenses
                .Where(e => e.CategoryId == category.CategoryId)
                .ToList();

            // Calculate the total spent within this category
            decimal totalSpent = categoryExpenses
                .Sum(e => e.ExpenseAmount);

            // Find the category's assigned spending limit, if one exists
            var budgetCategory = currentBudget?.BudgetCategories
                .FirstOrDefault(bc => bc.CategoryId == category.CategoryId);

            // Calculate the category's percentage of total spending
            decimal spendingPercentage = dashboard.TotalExpenses > 0
                ? (totalSpent / dashboard.TotalExpenses) * 100 : 0;

            // Create the category spending summary
            var categorySummary = new DashboardCategoryViewModel
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                TotalSpent = totalSpent,
                ExpenseCount = categoryExpenses.Count,
                SpendingPercentage = spendingPercentage,
                BudgetAmount = budgetCategory?.BudgetAmount
            };

            // Add the summary to the dashboard
            dashboard.CategorySpending.Add(categorySummary);
        }

        // Sort categories from highest to lowest spending
        dashboard.CategorySpending = dashboard.CategorySpending
            .OrderByDescending(c => c.TotalSpent)
            .ThenBy(c => c.CategoryName)
            .ToList();


        /* ----------------------------------------
                    BUDGET NOTIFICATIONS
        ------------------------------------------- */

        // Check whether a budget exists for the selected period
        if (currentBudget is not null)
        {
            // Check each category's spending against its limit
            foreach (var category in dashboard.CategorySpending)
            {
                // Skip categories without assigned spending limits
                if (!category.BudgetAmount.HasValue)
                {
                    continue;
                }

                // Retrieve the category spending limit
                decimal budgetAmount = category.BudgetAmount.Value;

                // Check whether the category is over budget
                if (category.IsOverBudget)
                {
                    decimal exceededAmount =
                        category.TotalSpent - budgetAmount;

                    dashboard.BudgetWarnings.Add(
                        $"{category.CategoryName} is over budget by " +
                        $"{exceededAmount:C}.");
                }

                // Warn the user when approaching a spending limit
                else if (budgetAmount > 0 &&
                         category.TotalSpent >= budgetAmount * 0.80m)
                {
                    decimal percentage =
                        (category.TotalSpent / budgetAmount) * 100;

                    dashboard.BudgetWarnings.Add(
                        $"You have used {percentage:F1}% of your " +
                        $"{category.CategoryName} budget.");
                }
            }

            // Check whether total expenses exceed total planned spending
            if (dashboard.TotalExpenses > dashboard.TotalBudgeted)
            {
                decimal exceededAmount =
                    dashboard.TotalExpenses - dashboard.TotalBudgeted;

                dashboard.BudgetWarnings.Add(
                    $"Your total spending exceeds your planned budget " +
                    $"by {exceededAmount:C}.");
            }
        }


        /* ----------------------------------------
                    SPENDING INSIGHTS
        ------------------------------------------- */

        // Check whether enough expense data exists
        if (dashboard.TotalExpenses > 0)
        {
            // Identify the category with the highest spending
            var highestCategory = dashboard.CategorySpending
                .FirstOrDefault(c => c.TotalSpent > 0);

            if (highestCategory is not null)
            {
                dashboard.SpendingInsights.Add(
                    $"{highestCategory.CategoryName} is your largest " +
                    $"spending category, accounting for " +
                    $"{highestCategory.SpendingPercentage:F1}% " +
                    $"of your monthly expenses.");
            }

            // Identify categories that have exceeded their spending limits
            var overBudgetCategories = dashboard.CategorySpending
                .Where(c => c.IsOverBudget)
                .ToList();

            foreach (var category in overBudgetCategories)
            {
                decimal exceededAmount =
                    category.TotalSpent - (category.BudgetAmount ?? 0m);

                dashboard.SpendingInsights.Add(
                    $"Review your {category.CategoryName} spending. " +
                    $"Reducing spending by {exceededAmount:C} would " +
                    $"bring this category within its planned limit.");
            }
        }
        else
        {
            dashboard.SpendingInsights.Add(
                "Add expense records to receive personalized spending insights.");
        }

        // Compare monthly income and expenses
        if (dashboard.NetCashFlow < 0)
        {
            dashboard.SpendingInsights.Add(
                $"Your expenses exceed your recorded income by " +
                $"{Math.Abs(dashboard.NetCashFlow):C}.");
        }
        else if (dashboard.NetCashFlow > 0)
        {
            dashboard.SpendingInsights.Add(
                $"You have a positive net cash flow of " +
                $"{dashboard.NetCashFlow:C}. Consider contributing " +
                $"some of this amount toward your savings goals.");
        }


        /* ----------------------------------------
                    RETURN DASHBOARD
        ------------------------------------------- */

        // Return the dashboard with the calculated financial information
        return View(dashboard);
    }
}