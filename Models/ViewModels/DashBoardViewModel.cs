using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Models.ViewModels;

// ViewModels are used to transfer data between the API and clients.
// ViewModel for displaying the user's financial dashboard
public class DashboardViewModel
{
    /* ----------------------------------
            USER INFORMATION
    ------------------------------------- */

    // User's first name
    public string FirstName { get; set; } = string.Empty;


    /* ----------------------------------
            MONTH AND YEAR FILTER
    ------------------------------------- */

    // Selected month
    public int SelectedMonth { get; set; }

    // Selected year
    public int SelectedYear { get; set; }


    /* ----------------------------------
            FINANCIAL OVERVIEW
    ------------------------------------- */

    // Total income for the selected period
    public decimal TotalIncome { get; set; }

    // Total expenses for the selected period
    public decimal TotalExpenses { get; set; }

    // Calculate net cash flow
    public decimal NetCashFlow => TotalIncome - TotalExpenses;


    /* ----------------------------------
            BUDGET OVERVIEW
    ------------------------------------- */

    // Budget for the selected month and year
    public Budget? CurrentBudget { get; set; }

    // Total amount allocated to budget categories
    public decimal TotalBudgeted { get; set; }

    // Calculate the remaining budget
    public decimal RemainingBudget => TotalBudgeted - TotalExpenses;

    // Calculate the percentage of the budget spent
    public decimal BudgetPercentage => TotalBudgeted > 0
        ? (TotalExpenses / TotalBudgeted) * 100
        : 0;


    /* ----------------------------------
            RECENT TRANSACTIONS
    ------------------------------------- */

    // Recent income records
    public List<Income> RecentIncome { get; set; } = [];

    // Recent expense records
    public List<Expense> RecentExpenses { get; set; } = [];


    /* ----------------------------------
            CATEGORY SPENDING
    ------------------------------------- */

    // Spending breakdown by category
    public List<DashboardCategoryViewModel> CategorySpending
        { get; set; } = [];


    /* ----------------------------------
            NOTIFICATIONS AND INSIGHTS
    ------------------------------------- */

    // Budget warning messages
    public List<string> BudgetWarnings { get; set; } = [];

    // Personalized spending insights
    public List<string> SpendingInsights { get; set; } = [];


    /* ----------------------------------
            SAVINGS GOALS
    ------------------------------------- */

    // User's savings goals
    public List<SavingsGoal> SavingsGoals { get; set; } = [];
}


/* ----------------------------------
        CATEGORY SPENDING VIEWMODEL
------------------------------------- */

// ViewModel for displaying spending within an individual category
public class DashboardCategoryViewModel
{
    // Category information
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    // Actual spending for the selected period
    public decimal TotalSpent { get; set; }

    // Number of expenses within the category
    public int ExpenseCount { get; set; }

    // Percentage of total monthly expenses
    public decimal SpendingPercentage { get; set; }

    // Planned spending limit, if one exists
    public decimal? BudgetAmount { get; set; }

    // Calculate the remaining category budget
    public decimal? RemainingBudget => BudgetAmount - TotalSpent;

    // Determine whether the category is over budget
    public bool IsOverBudget => BudgetAmount.HasValue && TotalSpent > BudgetAmount.Value;
}