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
                    Read All/Read One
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
}