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
    // Dependency injection of IBudgetCategoryRepository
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
                        DETAILS
    ------------------------------------------- */

    // Index - display all budget categories for the logged-in user
    public async Task<IActionResult> Index()
    {
        // ------------------------------------------------------
        // I think I need this part to check that the category belongs to the user... or do I?
        // Remove if not necessary 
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
        // ------------------------------------------------------

        // Get all budgets

        // Get all budget categories
        var budgetCategories = await _budgetCategoryRepo.ReadAllAsync();

        // Filter budget categories to only include those belonging to the logged-in user's categories
        var userBudgetCategories = budgetCategories.Where(bc => bc.Category.UserId == userId);

        // Return the view with all the user's categories
        return View(budgetCategories);

    }
}