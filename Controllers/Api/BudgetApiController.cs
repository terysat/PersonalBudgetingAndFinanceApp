using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalBudgetingAndFinanceApp.Models.ViewModels;
using PersonalBudgetingAndFinanceApp.Services;
using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Controllers.Api;

// REST API controller for managing budgets and retrieving budget progress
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

    /* ----------------------------------------
                GET ALL BUDGETS
    ------------------------------------------- */

    // GET: /api/budgets - retrieve all budgets for the logged-in user
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // If the user is not authenticated, challenge them to log in
        if (userId is null)
        {
            return Challenge();
        }

        // Get all budgets
        var budgets = await _budgetRepo.ReadAllAsync();

        // Filter budgets to only include those belonging to the logged-in user
        // Select only the budget information needed by the API
        var userBudgets = budgets
            .Where(b => b.UserId == userId)
            .Select(b => new
            {
                b.BudgetId,
                b.BudgetName,
                b.Month,
                b.Year,
                b.ExpectedIncome
            })
            .ToList();

        // Return the budgets as JSON
        return Ok(userBudgets);
    }

    /* ----------------------------------------
                    GET ONE BUDGET
    ------------------------------------------- */

    // GET: /api/budgets/2 - retrieve one budget
    [HttpGet("{id:int}", Name = "GetBudgetById")]
    public async Task<IActionResult> GetById(int id)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // If the user is not authenticated, challenge them to log in
        if (userId is null)
        {
            return Unauthorized();
        }

        // Get the budget by ID
        var budget = await _budgetRepo.ReadAsync(id);

        // Make sure the budget exists AND belongs to this user
        if (budget is null || budget.UserId != userId)
        {
            return NotFound();
        }

        // Return HTTP 200 with the budget information as JSON
        return Ok(new
        {
            budget.BudgetId,
            budget.BudgetName,
            budget.Month,
            budget.Year,
            budget.ExpectedIncome
        });
    }

    /* ----------------------------------------
                POST CREATE BUDGET
    ------------------------------------------- */

    // POST: /api/budgets - create a new budget
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] BudgetApiRequestViewModel newBudget)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // Make sure the user is authenticated
        if (userId is null)
        {
            return Challenge();
        }


        // Get the names of all 12 months
        var months = System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat.MonthNames.Take(12);

        // Check if the selected month is valid
        if (!months.Contains(newBudget.Month))
        {
            return BadRequest("Select a valid month.");
        }

        // Get all existing budgets
        var budgets = await _budgetRepo.ReadAllAsync();

        // Check if the user already has a budget for the selected month and year
        bool budgetExists = budgets.Any(b =>
            b.UserId == userId &&
            b.Month == newBudget.Month &&
            b.Year == newBudget.Year);

        // Prevent duplicate monthly budgets
        if (budgetExists)
        {
            return Conflict(
                $"You already have a budget for {newBudget.Month} {newBudget.Year}.");
        }


        // Create a Budget entity using the request information
        var budget = new Budget
        {
            // Automatically generate the budget name
            BudgetName = $"{newBudget.Month} {newBudget.Year}",
            Month = newBudget.Month,
            Year = newBudget.Year,
            ExpectedIncome = newBudget.ExpectedIncome,
            UserId = userId
        };

        // Save the new budget using the repository
        var createdBudget = await _budgetRepo.CreateAsync(budget);

        return CreatedAtRoute("GetBudgetById", new { id = createdBudget.BudgetId }, new
        {
            createdBudget.BudgetId,
            createdBudget.BudgetName,
            createdBudget.Month,
            createdBudget.Year,
            createdBudget.ExpectedIncome
        });
    }

    /* ----------------------------------------
                PUT UPDATE BUDGET
    ------------------------------------------- */


    // PUT: /api/budgets/2 - update an existing budget
    [HttpPut("{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, [FromBody] BudgetApiRequestViewModel updatedBudget)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // Make sure the user is authenticated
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

        // Get the names of all 12 months
        var months = System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat.MonthNames.Take(12);

        // Check if the selected month is valid
        if (!months.Contains(updatedBudget.Month))
        {
            return BadRequest("Select a valid month.");
        }

        // Get all existing budgets
        var budgets = await _budgetRepo.ReadAllAsync();

        // Check if another budget exists for the selected month and year
        bool budgetExists = budgets.Any(b =>
            b.UserId == userId &&
            b.Month == updatedBudget.Month &&
            b.Year == updatedBudget.Year &&
            b.BudgetId != id);

        // Prevent duplicate monthly budgets
        if (budgetExists)
        {
            return Conflict(
                $"You already have a budget for {updatedBudget.Month} {updatedBudget.Year}.");
        }

        // Calculate the total amount already allocated to budget categories
        decimal totalAllocated = budget.BudgetCategories
            .Sum(bc => bc.BudgetAmount);

        // Prevent expected income from being reduced below existing allocations
        if (updatedBudget.ExpectedIncome < totalAllocated)
        {
            return BadRequest(
                $"Expected income cannot be less than your existing " +
                $"budget allocations of {totalAllocated:C}.");
        }

        // Update the budget properties with the new information
        budget.BudgetName = $"{updatedBudget.Month} {updatedBudget.Year}";
        budget.Month = updatedBudget.Month;
        budget.Year = updatedBudget.Year;
        budget.ExpectedIncome = updatedBudget.ExpectedIncome;


        // Update the budget using the repository
        var updated = await _budgetRepo.UpdateAsync(id, budget);

        // Make sure the update was successful
        if (updated is null)
        {
            return NotFound();
        }

        // Return HTTP 204 No Content
        return NoContent();
    }

    /* ----------------------------------------
            DELETE BUDGET
    ------------------------------------------- */

    // DELETE: /api/budgets/2 - delete an existing budget
    [HttpDelete("{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // Make sure the user is authenticated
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

        // Delete the budget using the repository
        var deleted = await _budgetRepo.DeleteAsync(id);

        // Check if deletion was successful
        if (!deleted)
        {
            return NotFound();
        }

        // Return HTTP 204 No Content
        return NoContent();
    }





}