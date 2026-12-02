using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalBudgetingAndFinanceApp.Models.Entities;
using PersonalBudgetingAndFinanceApp.Services;

namespace PersonalBudgetingAndFinanceApp.Controllers;

// Controller for managing budget categories
// [Authorize] attribute ensures that only authenticated users can access the actions in this controller
[Authorize]
public class BudgetCategoryController : Controller
{
    // Dependency injection of IBudgetCategoryRepository, ICategoryRepository, and IBudgetRepository
    private readonly IBudgetCategoryRepository _budgetCategoryRepo;
    private readonly ICategoryRepository _categoryRepo;
    private readonly IBudgetRepository _budgetRepo;

    // Constructor for BudgetCategoryController
    public BudgetCategoryController(
        IBudgetCategoryRepository budgetCategoryRepo,
        ICategoryRepository categoryRepo,
        IBudgetRepository budgetRepo)
    {
        _budgetCategoryRepo = budgetCategoryRepo;
        _categoryRepo = categoryRepo;
        _budgetRepo = budgetRepo;
    }

    /* ----------------------------------------
                        INDEX
    ------------------------------------------- */

    // Index - display all budget categories for the logged-in user
    public async Task<IActionResult> Index()
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // If the user is not authenticated, challenge them to log in
        if (userId is null)
        {
            return Challenge();
        }

        // Get all budget categories
        var budgetCategories = await _budgetCategoryRepo.ReadAllAsync();

        // Filter budget categories to only include those belonging to the logged-in user's categories
        var userBudgetCategories = budgetCategories.Where(bc => bc.Category?.UserId == userId && bc.Budget?.UserId == userId);

        // Return the view with all the user's budget categories
        return View(userBudgetCategories);

    }

    /* ----------------------------------------
                        DETAILS
    ------------------------------------------- */

    // Details - display one budget category
    public async Task<IActionResult> Details(int budgetId, int categoryId)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // If the user is not authenticated, challenge them to log in
        if (userId is null)
        {
            return Challenge();
        }
        
        // Get the budget category using both primary key values
        var budgetCategory = await _budgetCategoryRepo.ReadAsync(budgetId, categoryId);

        // Make sure the budget category exists AND both related entities belong to the logged-in user
        if (budgetCategory is null || budgetCategory.Category?.UserId != userId || budgetCategory.Budget?.UserId != userId)
        {
            return NotFound();
        }

        // Return the view with the specific budget category details
        return View(budgetCategory);
    }

    /* ----------------------------------------
                        CREATE
    ------------------------------------------- */

    // GET: /BudgetCategory/Create - display the form to create a new budget category
    // [HttpGet] attribute indicates that this action responds to GET requests
    [HttpGet]
    public async Task<IActionResult> Create(int? budgetId)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        
        // If the user is not authenticated, challenge them to log in
        if (userId is null)
        {
            return Challenge();
        }

        // Get all budgets and categories
        var budgets = await _budgetRepo.ReadAllAsync();
        var categories = await _categoryRepo.ReadAllAsync();

        // Filter budgets and categories to only include those belonging to the logged-in user
        ViewData["budgets"] = budgets.Where(b => b.UserId == userId);
        ViewData["categories"] = categories.Where(c => c.UserId == userId);

        // Make sure the selected budget belongs to the logged-in user
        if (budgetId.HasValue &&
            !budgets.Any(b => b.BudgetId == budgetId.Value && b.UserId == userId))
        {
            return NotFound();
        }

        // Create a model with the selected budget ID
        var budgetCategory = new BudgetCategory
        {
            BudgetId = budgetId ?? 0
        };

        // Return the view with the budget preselected
        return View(budgetCategory);
    }

    // POST: /BudgetCategory/Create - handle the form submission to create a new budget category
    // [HttpPost] attribute indicates that this action responds to POST requests
    // [ValidateAntiForgeryToken] attribute helps prevent Cross-Site Request Forgery (CSRF) attacks
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("BudgetId,CategoryId,BudgetAmount")] BudgetCategory budgetCategory)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // Make sure the user is authenticated
        if (userId is null)
        {
            return Challenge();
        }
        
        // Make sure the user selected a budget
        if (budgetCategory.BudgetId <= 0)
        {
            ModelState.AddModelError("BudgetId", "Please select a budget");
        }

        // Make sure the user selected a category
        if (budgetCategory.CategoryId <= 0)
        {
            ModelState.AddModelError("CategoryId", "Please select a category.");
        }

        // If either selection is missing, return to the form
        if (!ModelState.IsValid)
        {
            // Get all budgets and categories
            var budgets = await _budgetRepo.ReadAllAsync();
            var categories = await _categoryRepo.ReadAllAsync();

            // Filter budgets and categories to only include those belonging to the logged-in user
            ViewData["budgets"] = budgets.Where(b => b.UserId == userId);
            ViewData["categories"] = categories.Where(c => c.UserId == userId);

            // Return the view with the budget category model to display validation errors
            return View(budgetCategory);

        }

        // Find the selected budgets and categories
        var budget = await _budgetRepo.ReadAsync(budgetCategory.BudgetId);
        var category = await _categoryRepo.ReadAsync(budgetCategory.CategoryId);

        // Make sure the budget and category exists AND belong to the logged-in user
        if (budget is null || category is null || budget.UserId != userId || category.UserId != userId)
        {
            return NotFound();
        }

        // Check if this budget category already exists
        var existingBudgetCategory = await _budgetCategoryRepo.ReadAsync(
            budgetCategory.BudgetId, 
            budgetCategory.CategoryId);

        // Add a validation error if this category is already assigned to the selected budget
        if (existingBudgetCategory is not null)
        {
            ModelState.AddModelError("", "This category has already been added to this budget.");
        }

        // Calculate the total amount already allocated to budget categories
        decimal totalAllocated = budget.BudgetCategories
            .Sum(bc => bc.BudgetAmount);

        // Calculate the new total if this category is added
        decimal newTotal = totalAllocated + budgetCategory.BudgetAmount;

        // Calculate the remaining income available to allocate
        decimal availableAmount = budget.ExpectedIncome - totalAllocated;

        // Prevent allocations from exceeding expected income
        if (newTotal > budget.ExpectedIncome)
        {
            ModelState.AddModelError("BudgetAmount",
                $"This amount exceeds your available budget. " +
                $"Available to allocate: {availableAmount:C}.");
        }

        // Check if submitted information is valid
        if(!ModelState.IsValid)
        {
            // Get all budgets and categories
            var budgets = await _budgetRepo.ReadAllAsync();
            var categories = await _categoryRepo.ReadAllAsync();

            // Filter budgets and categories to only include those belonging to the logged-in user
            ViewData["budgets"] = budgets.Where(b => b.UserId == userId);
            ViewData["categories"] = categories.Where(c => c.UserId == userId);

            // Return the view with the budget category model to display validation errors
            return View(budgetCategory);
        }

        // Save the budget category using _budgetCategoryRepo.CreateAsync()
        await _budgetCategoryRepo.CreateAsync(budgetCategory);
        
        // Redirect to the associated budget's Details page
        return RedirectToAction("Details", "Budget", new {id = budgetCategory.BudgetId});
        
    }

    /* ----------------------------------------
                        EDIT
    ------------------------------------------- */

    // GET: /BudgetCategory/Edit - display the form to edit an existing budget category
    // [HttpGet] attribute indicates that this action responds to GET requests
    [HttpGet]
    public async Task<IActionResult> Edit (int budgetId, int categoryId)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // Make sure the user is authenticated
        if (userId is null)
        {
            return Challenge();
        }

        // Get the budget category using both primary key values
        var budgetCategory = await _budgetCategoryRepo.ReadAsync(budgetId, categoryId);

        // Make sure the budget category exists AND both related entities belong to the logged-in user
        if (budgetCategory is null || budgetCategory.Category?.UserId != userId || budgetCategory.Budget?.UserId != userId)
        {
            return NotFound();
        }

        // Return the view for editing a new budget category
        return View(budgetCategory);
    }

    // POST: /BudgetCategory/Edit - handle the form submission to edit an existing budget catefory
    // [HttpPost] attribute indicates that this action responds to POST requests
    // [ValidateAntiForgeryToken] attribute helps prevent Cross-Site Request Forgery (CSRF) attacks
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit (int budgetId, int categoryId, [Bind("BudgetAmount")] BudgetCategory budgetCategory)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // Make sure the user is authenticated
        if (userId is null)
        {
            return Challenge();
        }

        // Get the budget category using both primary key values
        var existingBudgetCategory = await _budgetCategoryRepo.ReadAsync(budgetId, categoryId);

        // Make sure the budget category exists AND both related entities belong to the logged-in user
        if (existingBudgetCategory is null || existingBudgetCategory.Category?.UserId != userId || existingBudgetCategory.Budget?.UserId != userId)
        {
            return NotFound();
        }

        // The IDs are supplied through route parameters, not the bound model
        ModelState.Remove(nameof(BudgetCategory.BudgetId));
        ModelState.Remove(nameof(BudgetCategory.CategoryId));

        // Retrieve the associated budget and its category allocations
        var budget = await _budgetRepo.ReadAsync(budgetId);

        // Make sure the budget exists and belongs to the logged-in user
        if (budget is null || budget.UserId != userId)
        {
            return NotFound();
        }

        // Calculate total allocations, excluding the category being edited
        decimal totalAllocated = budget.BudgetCategories
            .Where(bc => bc.CategoryId != categoryId)
            .Sum(bc => bc.BudgetAmount);

        // Calculate the new total using the updated amount
        decimal newTotal = totalAllocated + budgetCategory.BudgetAmount;

        // Calculate the available amount
        decimal availableAmount = budget.ExpectedIncome - totalAllocated;

        // Prevent allocations from exceeding expected income
        if (newTotal > budget.ExpectedIncome)
        {
            ModelState.AddModelError("BudgetAmount",
                $"This amount exceeds your available budget. " +
                $"Available to allocate: {availableAmount:C}.");
        }

        // Check if the submitted information is valid 
        if (!ModelState.IsValid)
        {
            // Keep the submitted amount so the user can correct it
            existingBudgetCategory.BudgetAmount = budgetCategory.BudgetAmount;

            // Return the view with the budget category model to display validation errors
            return View(existingBudgetCategory);
        }

        // Update the budget amount using the repository
        existingBudgetCategory.BudgetAmount = budgetCategory.BudgetAmount;

        // Save the updated budget category using the repository
        var updated = await _budgetCategoryRepo.UpdateAsync(budgetId, categoryId, existingBudgetCategory);

        // Make sure the budget category was successfully updated
        if (updated is null)
        {
            return NotFound();
        }

        // Redirect to the associated budget's Details page
        return RedirectToAction("Details", "Budget", new {id = budgetId});   
    }

    /* ----------------------------------------
                        DELETE
    ------------------------------------------- */

    // GET: /BudgetCategory/Delete - display the budget category to be deleted 
    // [HttpGet] attribute indicates that this action responds to GET requests
    [HttpGet]
    public async Task<IActionResult> Delete (int budgetId, int categoryId)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // Make sure the user is authenticated
        if (userId is null)
        {
            return Challenge();
        }

        // Get the budget category using both primary key values
        var budgetCategory = await _budgetCategoryRepo.ReadAsync(budgetId, categoryId);

        // Make sure the budget category exists AND both related entities belong to the logged-in user
        if (budgetCategory is null || budgetCategory.Category?.UserId != userId || budgetCategory.Budget?.UserId != userId)
        {
            return NotFound();
        }

        // Return the view for deleting the budget category
        return View(budgetCategory);
    }

    // POST: /BudgetCategory/Delete - handle the form submission to delete a budget category
    // [HttpPost] attribute indicates that this action responds to POST requests
    // [ValidateAntiForgeryToken] attribute helps prevent Cross-Site Request Forgery (CSRF) attacks
    // [ActionName("Delete")] attribute specifies that this action should be treated as the "Delete" action, even though the method name is "DeleteConfirmed"
    [HttpPost]
    [ValidateAntiForgeryToken]
    [ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed (int budgetId, int categoryId)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // Make sure the user is authenticated
        if (userId is null)
        {
            return Challenge();
        }

        // Get the budget category using both primary key values
        var budgetCategory = await _budgetCategoryRepo.ReadAsync(budgetId, categoryId);

        // Make sure the budget category exists AND both related entities belong to the logged-in user
        if (budgetCategory is null || budgetCategory.Category?.UserId != userId || budgetCategory.Budget?.UserId != userId)
        {
            return NotFound();
        }

        // Delete the budget category using the repository
        var deleted = await _budgetCategoryRepo.DeleteAsync(budgetId, categoryId);

        // If deletion was blocked, display the error message
        if (!deleted)
        {
            ModelState.AddModelError(
                "",
                "The budget category could not be deleted."
            );

            // Return to the Delete confirmation page
            return View("Delete", budgetCategory);
        }

        // Redirect to Index
        return RedirectToAction("Details", "Budget", new {id = budgetId}); 
    }
}