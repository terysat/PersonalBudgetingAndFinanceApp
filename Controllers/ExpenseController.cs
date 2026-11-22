using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalBudgetingAndFinanceApp.Models.Entities;
using PersonalBudgetingAndFinanceApp.Services;

namespace PersonalBudgetingAndFinanceApp.Controllers;

// Controller for managing expenses
// [Authorize] attribute ensures that only authenticated users can access the actions in this controller
[Authorize]
public class ExpenseController : Controller
{
    // Dependency injection of IExpenseRepository and ICategoryRepository
    private readonly IExpenseRepository _expenseRepo;
    private readonly ICategoryRepository _categoryRepo;

    // Constructor for ExpenseController
    public ExpenseController(
        IExpenseRepository expenseRepo,
        ICategoryRepository categoryRepo)
    {
        _expenseRepo = expenseRepo;
        _categoryRepo = categoryRepo;
    }

    /* ----------------------------------------
                        DETAILS
    ------------------------------------------- */

    // Index - display all expenses for the logged-in user
    public async Task<IActionResult> Index()
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // If the user is not authenticated, challenge them to log in
        if (userId is null)
        {
            return Challenge();
        }
        
        // Get all expenses
        var expenses = await _expenseRepo.ReadAllAsync();

        // Filter expenses to only include those belonging to the logged-in user
        var userExpenses = expenses.Where(e => e.UserId == userId);

        // Return the view with all the user's expenses
        return View(userExpenses);

    }

    // Details - display one expense
    public async Task<IActionResult> Details(int id)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // If the user is not authenticated, challenge them to log in
        if (userId is null)
        {
            return Challenge();
        }

        // Get the expense by ID
        var expense = await _expenseRepo.ReadAsync(id);

        // Make sure the expense exists AND belongs to this user
        if (expense is null || expense.UserId != userId)
        {
            return NotFound();
        }

        // Return the view with the specific expense details
        return View(expense);
    }

    /* ----------------------------------------
                        CREATE
    ------------------------------------------- */

    // GET: /Expense/Create - display the form to create a new expense
    // [HttpGet] attribute indicates that this action responds to GET requests
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        
        // If the user is not authenticated, challenge them to log in
        if (userId is null)
        {
            return Challenge();
        }
        
        // Get all categories
        var categories = await _categoryRepo.ReadAllAsync();

        // Filter categories to only include those belonging to the logged-in user
        ViewData["categories"] = categories.Where(c => c.UserId == userId);

        // Return the view for creating a new expense
        return View();
    }

    // POST: /Expense/Create - handle the form submission to create a new expense
    // [HttpPost] attribute indicates that this action responds to POST requests
    // [ValidateAntiForgeryToken] attribute helps prevent Cross-Site Request Forgery (CSRF) attacks
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Expense expense)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // Make sure the user is authenticated
        if (userId is null)
        {
            return Challenge();
        }

        // Find the selected category
        var category = await _categoryRepo.ReadAsync(expense.CategoryId);

        // Makes sure the category exists AND belongs to this user
        if (category is null || category.UserId != userId)
        {
            return NotFound();
        }

        // Assign the logged-in user's ID
        expense.UserId = userId;

        // UserId was assigned after model binding, so clear any previous validation error for it
        // This is necessary because the model state may have been validated before the UserId was set, leading to a validation error for a required field.
        ModelState.Remove("UserId");

        // Check if submitted information is valid
        if (!ModelState.IsValid)
        {
            // Reload categories for the dropdown
            var categories = await _categoryRepo.ReadAllAsync();

            // Filter categories to only include those belonging to the logged-in user
            ViewData["categories"] = categories.Where(c => c.UserId == userId);

            // Return the view with the expense model to display validation errors
            return View(expense);
        }

        // Save the expense using _expenseRepo.CreateAsync()
        await _expenseRepo.CreateAsync(expense);

        // Redirect to Index
        return RedirectToAction("Index", "Expense");
    }

    /* ----------------------------------------
                        EDIT
    ------------------------------------------- */

    // GET: /Expense/Edit - display the form to edit an existing expense
    // [HttpGet] attribute indicates that this action responds to GET requests
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // Make sure the user is authenticated
        if (userId is null)
        {
            return Challenge();
        }

        // Get the expense by ID
        var expense = await _expenseRepo.ReadAsync(id);

        // Make sure the expense exists AND belongs to this user
        if (expense is null || expense.UserId != userId)
        {
            return NotFound();
        }

        // Get all categories
        var categories = await _categoryRepo.ReadAllAsync();

        // Filter categories to only include those belonging to the logged-in user
        ViewData["categories"] = categories.Where(c => c.UserId == userId);

        // Return the view for editing the expense
        return View(expense);
    }

    // POST: /Expense/Edit - handle the form submission to edit an existing expense
    // [HttpPost] attribute indicates that this action responds to POST requests
    // [ValidateAntiForgeryToken] attribute helps prevent Cross-Site Request Forgery (CSRF) attacks
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Expense expense)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // Make sure the user is authenticated
        if (userId is null)
        {
            return Challenge();
        }

        // Make sure the ID matches the expense being edited
        if (id != expense.ExpenseId)
        {
            return NotFound();
        }
        
        // Get the expense by ID
        var existingExpense = await _expenseRepo.ReadAsync(id);

        // Make sure the expense exists AND belongs to this user
        if (existingExpense is null || existingExpense.UserId != userId)
        {
            return NotFound();
        }

        // Find the selected category
        var category = await _categoryRepo.ReadAsync(expense.CategoryId);

        // Make sure the category exists AND belongs to this user
        if (category is null || category.UserId != userId)
        {
            return NotFound();
        }

        // Assign the logged-in users ID
        expense.UserId = userId;

        // UserID was assigned after model binding, so clear any previous validation error for it
        // This is necessary because the model state may have been validated before the UserId was set, leading to a validation error for a required field.
        ModelState.Remove("UserId");

        // Check if submitted information is valid
        if (!ModelState.IsValid)
        {
            // Reload categories for the dropdown
            var categories = await _categoryRepo.ReadAllAsync();

            // Filter categories to only include those belonging to the logged-in user
            ViewData["categories"] = categories.Where(c => c.UserId == userId);

            // Return the view with the expense model to display validation errors
            return View(expense);
        }

        // Update the expense using the repository
        var updated = await _expenseRepo.UpdateAsync(id, expense);

        // Make sure the expense was updated successfully
        if (updated is null)
        {
            return NotFound();
        }

        // Redirect to Index
        return RedirectToAction("Index", "Expense");        
    }

    /* ----------------------------------------
                        DELETE
    ------------------------------------------- */

    // GET: /Expense/Delete - display the expense to be deleted 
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

        // Get the expense by ID
        var expense = await _expenseRepo.ReadAsync(id);

        // Make sure the expense exists AND belongs to this user
        if (expense is null || expense.UserId != userId)
        {
            return NotFound();
        }

        // Get all categories
        var categories = await _categoryRepo.ReadAllAsync();

        // Filter categories to only include those belonging to the logged-in user
        ViewData["categories"] = categories.Where(c => c.UserId == userId);

        // Return the view for deleting the expense
        return View(expense);
    }

    // POST: /Expense/Delete - handle the form submission to delete an expense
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
        
        // Get the expense by ID
        var expense = await _expenseRepo.ReadAsync(id);

        // Make sure the expense exists AND belongs to this user
        if (expense is null || expense.UserId != userId)
        {
            return NotFound();
        }

        // Delete the expense using the repository
        var deleted = await _expenseRepo.DeleteAsync(id);

        // Make sure the expense was deleted successfully
        if (!deleted)
        {
            return NotFound();
        }

        // Redirect to Index
        return RedirectToAction("Index", "Expense");  
    }

}