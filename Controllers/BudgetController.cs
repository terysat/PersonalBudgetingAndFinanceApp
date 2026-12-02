using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalBudgetingAndFinanceApp.Models.Entities;
using PersonalBudgetingAndFinanceApp.Services;
using PersonalBudgetingAndFinanceApp.Models.ViewModels;

namespace PersonalBudgetingAndFinanceApp.Controllers;

// Controller for managing budgets
// [Authorize] attribute ensures that only authenticated users can access the actions in this controller
[Authorize]
public class BudgetController : Controller
{
    // Dependency injection of IBudgetRepository
    private readonly IBudgetRepository _budgetRepo;

    // Constructor for BudgetController
    public BudgetController(IBudgetRepository budgetRepo, IExpenseRepository expenseRepo)
    {
        _budgetRepo = budgetRepo;
    }

    /* ----------------------------------------
                        INDEX
    ------------------------------------------- */

    // Index - display all budgets for the logged-in user
    public async Task<IActionResult> Index()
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
        var userBudgets = budgets.Where(b => b.UserId == userId);

        // Return the view with all the user's budgets
        return View(userBudgets);
    }

    /* ----------------------------------------
                        DETAILS
    ------------------------------------------- */

    // Details - display one budget
    public async Task<IActionResult> Details(int id)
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

        // Return the view with the specific budget details
        return View(budget);
    }

    /* ----------------------------------------
                        CREATE
    ------------------------------------------- */

    // GET: /Budget/Create - display the form to create a new budget
    // [HttpGet] attribute indicates that this action responds to GET requests
    [HttpGet]
    public IActionResult Create()
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        
        // If the user is not authenticated, challenge them to log in
        if (userId is null)
        {
            return Challenge();
        }

        // Return the view for creating a new budget
        return View();
    }

    // POST: /Budget/Create - handle the form submission to create a new budget
    // [HttpPost] attribute indicates that this action responds to POST requests
    // [ValidateAntiForgeryToken] attribute helps prevent Cross-Site Request Forgery (CSRF) attacks
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create (
        [Bind("Month,Year,ExpectedIncome")] Budget budget)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // Make sure the user is authenticated
        if (userId is null)
        {
            return Challenge();
        }

        // Assign the logged-in user's ID
        budget.UserId = userId;

        // UserId was assigned after model binding, so clear any previous validation error for it
        // This is necessary because the model state may have been validated before the UserId was set, leading to a validation error for a required field.
        ModelState.Remove("UserId");

        // Automatically generate the budget name from the month and year
        budget.BudgetName = $"{budget.Month} {budget.Year}";

        // BudgetName was generated after model binding,
        // so remove any previous validation errors for it
        ModelState.Remove("BudgetName");

        // Get the names of all 12 months
        var months = System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat.MonthNames.Take(12);

        // CHeck if the selected month is valid
        if (!months.Contains(budget.Month))
        {
            ModelState.AddModelError("Month", "Select a valid month");
        }

        // Get all existing budgets
        var budgets = await _budgetRepo.ReadAllAsync();

        // Check if the user already has a budget for the selected month and year
        bool budgetExists = budgets.Any(b =>
            b.UserId == userId &&
            b.Month == budget.Month &&
            b.Year == budget.Year);

        // Prevent duplicate monthly budgets
        if (budgetExists)
        {
            ModelState.AddModelError("Month",
                $"You already have a budget for {budget.Month} {budget.Year}.");
        }

        // Check if submitted information is valid
        if (!ModelState.IsValid)
        {
            // Return the view with the budget model to display validation errors
            return View(budget);
        }

        // Save the budget using _budgetRepo.CreateAsync()
        await _budgetRepo.CreateAsync(budget);

        // Redirect to Index
        return RedirectToAction("Index", "Budget");
    }

    /* ----------------------------------------
                        EDIT
    ------------------------------------------- */

    // GET: /Budget/Edit - display the form to edit an existing budget
    // [HttpGet] attribute indicates that this action responds to GET requests
    [HttpGet]
    public async Task<IActionResult> Edit (int id)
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

        // Return the view for editing the budget
        return View(budget);
    }

    // POST: /Budget/Edit - handle the form submission to edit an existing budget
    // [HttpPost] attribute indicates that this action responds to POST requests
    // [ValidateAntiForgeryToken] attribute helps prevent Cross-Site Request Forgery (CSRF) attacks
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("BudgetId,Month,Year,ExpectedIncome")] Budget budget)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // Make sure the user is authenticated
        if (userId is null)
        {
            return Challenge();
        }

        // Make sure the ID matches the budget being edited
        if (id != budget.BudgetId)
        {
            return NotFound();
        }

        // Get the budget by ID
        var existingBudget = await _budgetRepo.ReadAsync(id);

        // Make sure the budget exists AND belongs to this user
        if (existingBudget is null || existingBudget.UserId != userId)
        {
            return NotFound();
        }

        // Assign the logged-in user's ID
        budget.UserId = userId;

        // UserID was assigned after model binding, so clear any previous validation error for it
        // This is necessary because the model state may have been validated before the UserId was set, leading to a validation error for a required field.
        ModelState.Remove("UserId");

        // Automatically generate the budget name from the month and year
        budget.BudgetName = $"{budget.Month} {budget.Year}";

        // BudgetName was generated after model binding,
        // so remove any previous validation errors for it
        ModelState.Remove("BudgetName");

        // Get the names of all 12 months
        var months = System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat.MonthNames.Take(12);

        // Check if the selected month is valid
        if (!months.Contains(budget.Month))
        {
            ModelState.AddModelError("Month", "Select a valid month");
        }

        // Get all existing budgets
        var budgets = await _budgetRepo.ReadAllAsync();

        // Check if another budget exists for the selected month and year
        bool budgetExists = budgets.Any(b =>
            b.UserId == userId &&
            b.Month == budget.Month &&
            b.Year == budget.Year &&
            b.BudgetId != id);

        // Prevent duplicate monthly budgets
        if (budgetExists)
        {
            ModelState.AddModelError("Month",
                $"You already have a budget for {budget.Month} {budget.Year}.");
        }

        // Calculate the total amount already allocated to budget categories
        decimal totalAllocated = existingBudget.BudgetCategories
            .Sum(bc => bc.BudgetAmount);

        // Prevent expected income from being reduced below existing allocations
        if (budget.ExpectedIncome < totalAllocated)
        {
            ModelState.AddModelError("ExpectedIncome",
                $"Expected income cannot be less than your existing " +
                $"budget allocations of {totalAllocated:C}.");
        }

        // Check if submitted information is valid
        if (!ModelState.IsValid)
        {
            // Return the view with the budget model to display validation errors
            return View(budget);
        }

        // Update the budget using the repository
        var updated = await _budgetRepo.UpdateAsync(id, budget);

        // Make sure the budget was updated successfully
        if (updated is null)
        {
            return NotFound();
        }

        // Redirect to Index
        return RedirectToAction("Index", "Budget");    
    }

    /* ----------------------------------------
                        DELETE
    ------------------------------------------- */

    // GET: /Budget/Delete - display the budget to be deleted 
    // [HttpGet] attribute indicates that this action responds to GET requests
    [HttpGet]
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

        // Return the view for deleting the budget
        return View(budget);
    }

    // POST: /Budget/Delete - handle the form submission to delete a budget
    // [HttpPost] attribute indicates that this action responds to POST requests
    // [ValidateAntiForgeryToken] attribute helps prevent Cross-Site Request Forgery (CSRF) attacks
    // [ActionName("Delete")] attribute specifies that this action should be treated as the "Delete" action, even though the method name is "DeleteConfirmed"
    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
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

        // Make sure the budget was deleted successfully
        if (!deleted)
        {
            return NotFound();
        }

        // Redirect to Index
        return RedirectToAction("Index", "Budget"); 
    }

    

    
}