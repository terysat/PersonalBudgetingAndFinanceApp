using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalBudgetingAndFinanceApp.Models.Entities;
using PersonalBudgetingAndFinanceApp.Services;

namespace PersonalBudgetingAndFinanceApp.Controllers;

// Controller for managing expenses
// [Authorize] attribute ensures that only authenticated users can access the actions in this controller
[Authorize]
public class CategoryController : Controller
{
    // Dependency injection of ICategoryRepository and IExpenseRepository 
    private readonly ICategoryRepository _categoryRepo;
    private readonly IExpenseRepository _expenseRepo;

    // Constructor for CategoryController
    public CategoryController(
        ICategoryRepository categoryRepo,
        IExpenseRepository expenseRepo)
    {
        _categoryRepo = categoryRepo;
        _expenseRepo = expenseRepo;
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


}