using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalBudgetingAndFinanceApp.Models.ViewModels;
using PersonalBudgetingAndFinanceApp.Services;

namespace PersonalBudgetingAndFinanceApp.Controllers;

// API controller for retrieving budget progress
[ApiController]
[Authorize]
[Route("api/budgets")]
public class BudgetApiController : ControllerBase
{
    // Dependency injection of repositories
    private readonly IBudgetRepository _budgetRepo;
    private readonly IExpenseRepository _expenseRepo;

    // Constructor for BudgetApiController
    public BudgetApiController(
        IBudgetRepository budgetRepo,
        IExpenseRepository expenseRepo)
    {
        _budgetRepo = budgetRepo;
        _expenseRepo = expenseRepo;
    }

    /* ----------------------------------------
                GET BUDGET PROGRESS
    ------------------------------------------- */

    // GetProgress - calculate budget vs. actual spending and return JSON
    // [HttpGet] attribute indicates that this action responds to GET requests
    [HttpGet("{id:int}/progress", Name = "GetBudgetProgress")]
    public async Task<IActionResult> GetProgress (int id)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // If the user is not authenticated, challenge them to log in
        if (userId is null)
        {
            return Challenge();
        }

        // Get the budget by ID
        var budget = await _budgetRepo.ReadAsync(id);

        // Make sure the budget exists AND belongs to this user
        if (budget is null || budget.UserId != userId)
        {
            return NotFound();
        }

        // Create a ViewModel to hold the budget progress information
        var budgetProgress = new BudgetProgressViewModel
        {
            BudgetId = budget.BudgetId,
            BudgetName = budget.BudgetName,
            Month = budget.Month,
            Year = budget.Year,
            CategoryProgress = new List<BudgetCategoryProgressViewModel>()
        };

        // Get all expenses
        var expenses = await _expenseRepo.ReadAllAsync();

        // Filter expenses to only include those belonging to the logged-in user
        var userExpenses = expenses.Where(e => e.UserId == userId);

        // Get the month names
        var monthNames = System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat.MonthNames;

        // Find the budget month number
        var budgetMonthNumber = Array.IndexOf(monthNames, budget.Month) + 1;

        // Filter expenses by the budget month and year
        var budgetExpenses = userExpenses.Where(e =>
            e.ExpenseDate.Month == budgetMonthNumber &&
            e.ExpenseDate.Year == budget.Year);

        // Loop through each category assigned to this budget
        foreach (var budgetCategory in budget.BudgetCategories)
        {
            // Get expenses that belong to the current budget category
            var categoryExpenses = budgetExpenses.Where(e =>
                e.CategoryId == budgetCategory.CategoryId);

            // Calculate the actual spending for this category
            var actualSpent = categoryExpenses.Sum(e => e.ExpenseAmount);

            // Calculate the remaining budget for this category
            var remaining = budgetCategory.BudgetAmount - actualSpent;

            // Calculate the percentage of the budget spent
            var percentage = budgetCategory.BudgetAmount > 0 ? (actualSpent / budgetCategory.BudgetAmount) * 100 : 0;

            // Add the category spending progress to the ViewModel
            budgetProgress.CategoryProgress.Add(new BudgetCategoryProgressViewModel
            {
                CategoryName = budgetCategory.Category?.CategoryName ?? "Unknown Category",
                BudgetAmount = budgetCategory.BudgetAmount,
                ActualSpent = actualSpent,
                Remaining = remaining,
                Percentage = percentage
            });
        }

        // Return HTTP 200 with the budget progress as JSON
        return Ok(budgetProgress);
    }
}