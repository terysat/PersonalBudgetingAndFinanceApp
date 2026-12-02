using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalBudgetingAndFinanceApp.Models.Entities;
using PersonalBudgetingAndFinanceApp.Services;

namespace PersonalBudgetingAndFinanceApp.Controllers;

// Controller for managing categories
// [Authorize] attribute ensures that only authenticated users can access the actions in this controller
[Authorize]
public class CategoryController : Controller
{
    // Dependency injection of ICategoryRepository 
    private readonly ICategoryRepository _categoryRepo;

    // Constructor for CategoryController
    public CategoryController(ICategoryRepository categoryRepo)
    {
        _categoryRepo = categoryRepo;
    }

    /* ----------------------------------------
                        DETAILS
    ------------------------------------------- */

    // Index - display all categories for the logged-in user
    public async Task<IActionResult> Index()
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
        var userCategories = categories.Where(c => c.UserId == userId);

        // Return the view with all the user's categories
        return View(userCategories);
    }

    // Details - display one category
    public async Task<IActionResult> Details(int id)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // If the user is not authenticated, challenge them to log in
        if (userId is null)
        {
            return Challenge();
        }

        // Get the category by ID
        var category = await _categoryRepo.ReadAsync(id);

        // Make sure the category exists AND belongs to this user
        if (category is null || category.UserId != userId)
        {
            return NotFound();
        }

        // Return the view with the specific category details
        return View(category);
    }

    /* ----------------------------------------
                        CREATE
    ------------------------------------------- */

    // GET: /Category/Create - display the form to create a new category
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

        // Return the view for creating a new category
        return View();
    }

    // POST: /Category/Create - handle the form submission to create a new category
    // [HttpPost] attribute indicates that this action responds to POST requests
    // [ValidateAntiForgeryToken] attribute helps prevent Cross-Site Request Forgery (CSRF) attacks
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create (Category category)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // Make sure the user is authenticated
        if (userId is null)
        {
            return Challenge();
        }

        // Assign the logged-in user's ID
        category.UserId = userId;

        // UserId was assigned after model binding, so clear any previous validation error for it
        // This is necessary because the model state may have been validated before the UserId was set, leading to a validation error for a required field.
        ModelState.Remove("UserId");

        // Check if submitted information is valid
        if (!ModelState.IsValid)
        {
            // Return the view with the category model to display validation errors
            return View(category);
        }

        // Save the category using _categoryRepo.CreateAsync()
        await _categoryRepo.CreateAsync(category);

        // Redirect to Index
        return RedirectToAction("Index", "Category");
    }

    /* ----------------------------------------
                        EDIT
    ------------------------------------------- */

    // GET: /Category/Edit - display the form to edit an existing category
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

        // Get the category by ID
        var category = await _categoryRepo.ReadAsync(id);

        // Make sure the category exists AND belongs to this user
        if (category is null || category.UserId != userId)
        {
            return NotFound();
        }

        // Return the view for editing the category
        return View(category);
    }

    // POST: /Category/Edit - handle the form submission to edit an existing category
    // [HttpPost] attribute indicates that this action responds to POST requests
    // [ValidateAntiForgeryToken] attribute helps prevent Cross-Site Request Forgery (CSRF) attacks
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category category)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // Make sure the user is authenticated
        if (userId is null)
        {
            return Challenge();
        }

        // Make sure the ID matches the category being edited
        if (id != category.CategoryId)
        {
            return NotFound();
        }

        // Get the category by ID
        var existingCategory = await _categoryRepo.ReadAsync(id);

        // Make sure the category exists AND belongs to this user
        if (existingCategory is null || existingCategory.UserId != userId)
        {
            return NotFound();
        }

        // Assign the logged-in user's ID
        category.UserId = userId;

        // UserID was assigned after model binding, so clear any previous validation error for it
        // This is necessary because the model state may have been validated before the UserId was set, leading to a validation error for a required field.
        ModelState.Remove("UserId");

        // Check if submitted information is valid
        if (!ModelState.IsValid)
        {
            // Return the view with the category model to display validation errors
            return View(category);
        }

        // Update the category using the repository
        var updated = await _categoryRepo.UpdateAsync(id, category);

        // Make sure the category was updated successfully
        if (updated is null)
        {
            return NotFound();
        }

        // Redirect to Index
        return RedirectToAction("Index", "Category");    
    }

    /* ----------------------------------------
                        DELETE
    ------------------------------------------- */

    // GET: /Category/Delete - display the category to be deleted 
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

        // Get the category by ID
        var category = await _categoryRepo.ReadAsync(id);

        // Make sure the category exists AND belongs to this user
        if (category is null || category.UserId != userId)
        {
            return NotFound();
        }

        // Return the view for deleting the category
        return View(category);
    }

    // POST: /Category/Delete - handle the form submission to delete a category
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
        
        // Get the category by ID
        var category = await _categoryRepo.ReadAsync(id);

        // Make sure the category exists AND belongs to this user
        if (category is null || category.UserId != userId)
        {
            return NotFound();
        }

        // Delete the category using the repository
        var deleted = await _categoryRepo.DeleteAsync(id);

        // If deletion was blocked, display the error message
        if (!deleted)
        {
            ModelState.AddModelError(
                "",
                "This category cannot be deleted because it is being used by expenses or budgets"
            );

            // Return to the Delete confirmation page
            return View("Delete", category);
        }

        // Redirect to Index
        return RedirectToAction("Index", "Category"); 
    }

    /* ----------------------------------
            ADD DEFAULT CATEGORIES
    ------------------------------------- */

    // POST: Add missing default categories for the logged-in user
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddDefaultCategories()
    {
        // Retrieve the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // Ensure the user is authenticated
        if (string.IsNullOrEmpty(userId))
        {
            return Challenge();
        }

        // Add any missing default categories
        int addedCount = await _categoryRepo.AddDefaultCategoriesAsync(userId);

        // Store a message to display after redirecting
        TempData["SuccessMessage"] = addedCount > 0
            ? $"{addedCount} default categories added successfully."
            : "You already have all default categories.";

        // Return to the category list
        return RedirectToAction(nameof(Index));
    }
}