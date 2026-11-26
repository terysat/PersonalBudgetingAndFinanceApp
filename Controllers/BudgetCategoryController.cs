
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Models.Entities;
using PersonalBudgetingAndFinanceApp.Services;

namespace PersonalBudgetingAndFinanceApp.Controllers;

[Authorize]
public class BudgetCategoryController : Controller
{
    private readonly ApplicationDbContext _context;

    public BudgetCategoryController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Get the currently logged-in user's ID.
    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }

    // Populate dropdowns with the current user's budgets and categories.
    private async Task PopulateDropdowns(
        string userId,
        int? selectedBudgetId = null,
        int? selectedCategoryId = null)
    {
        var budgets = await _context.Budgets
            .Where(b => b.UserId == userId)
            .OrderBy(b => b.BudgetName)
            .ToListAsync();

        var categories = await _context.Categories
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.CategoryName)
            .ToListAsync();

        ViewBag.BudgetId = new SelectList(
            budgets,
            "BudgetId",
            "BudgetName",
            selectedBudgetId);

        ViewBag.CategoryId = new SelectList(
            categories,
            "CategoryId",
            "CategoryName",
            selectedCategoryId);
    }

    // GET: BudgetCategory
    // Display all budget categories belonging to the current user.
    public async Task<IActionResult> Index()
    {
        var userId = GetUserId();

        var budgetCategories = await _context.BudgetCategories
            .Include(bc => bc.Budget)
            .Include(bc => bc.Category)
            .Where(bc =>
                bc.Budget!.UserId == userId &&
                bc.Category!.UserId == userId)
            .OrderBy(bc => bc.Budget!.BudgetName)
            .ThenBy(bc => bc.Category!.CategoryName)
            .ToListAsync();

        return View(budgetCategories);
    }

    // GET: BudgetCategory/Details
    public async Task<IActionResult> Details(
        int budgetId,
        int categoryId)
    {
        var userId = GetUserId();

        var budgetCategory = await _context.BudgetCategories
            .Include(bc => bc.Budget)
            .Include(bc => bc.Category)
            .FirstOrDefaultAsync(bc =>
                bc.BudgetId == budgetId &&
                bc.CategoryId == categoryId &&
                bc.Budget!.UserId == userId &&
                bc.Category!.UserId == userId);

        if (budgetCategory == null)
        {
            return NotFound();
        }

        return View(budgetCategory);
    }

    // GET: BudgetCategory/Create
    public async Task<IActionResult> Create()
    {
        var userId = GetUserId();

        await PopulateDropdowns(userId);

        return View();
    }

    // POST: BudgetCategory/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("BudgetId,CategoryId,BudgetAmount")]
        BudgetCategory budgetCategory)
    {
        var userId = GetUserId();

        // Validate the spending limit.
        if (budgetCategory.BudgetAmount < 0)
        {
            ModelState.AddModelError(
                nameof(budgetCategory.BudgetAmount),
                "The budget amount cannot be negative.");
        }

        // Verify that the selected budget belongs to this user.
        bool validBudget = await _context.Budgets.AnyAsync(b =>
            b.BudgetId == budgetCategory.BudgetId &&
            b.UserId == userId);

        // Verify that the selected category belongs to this user.
        bool validCategory = await _context.Categories.AnyAsync(c =>
            c.CategoryId == budgetCategory.CategoryId &&
            c.UserId == userId);

        if (!validBudget)
        {
            ModelState.AddModelError(
                nameof(budgetCategory.BudgetId),
                "Please select a valid budget.");
        }

        if (!validCategory)
        {
            ModelState.AddModelError(
                nameof(budgetCategory.CategoryId),
                "Please select a valid category.");
        }

        // Check whether this category already exists in the selected budget.
        bool alreadyExists = await _context.BudgetCategories.AnyAsync(bc =>
            bc.BudgetId == budgetCategory.BudgetId &&
            bc.CategoryId == budgetCategory.CategoryId);

        if (alreadyExists)
        {
            ModelState.AddModelError(
                string.Empty,
                "This category has already been added to this budget.");
        }

        if (ModelState.IsValid)
        {
            _context.BudgetCategories.Add(budgetCategory);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        await PopulateDropdowns(
            userId,
            budgetCategory.BudgetId,
            budgetCategory.CategoryId);

        return View(budgetCategory);
    }

    // GET: BudgetCategory/Edit
    public async Task<IActionResult> Edit(
        int budgetId,
        int categoryId)
    {
        var userId = GetUserId();

        var budgetCategory = await _context.BudgetCategories
            .FirstOrDefaultAsync(bc =>
                bc.BudgetId == budgetId &&
                bc.CategoryId == categoryId &&
                bc.Budget!.UserId == userId &&
                bc.Category!.UserId == userId);

        if (budgetCategory == null)
        {
            return NotFound();
        }

        await PopulateDropdowns(
            userId,
            budgetCategory.BudgetId,
            budgetCategory.CategoryId);

        return View(budgetCategory);
    }

    // POST: BudgetCategory/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int budgetId,
        int categoryId,
        [Bind("BudgetId,CategoryId,BudgetAmount")]
        BudgetCategory budgetCategory)
    {
        var userId = GetUserId();

        // The composite key must not change.
        if (budgetId != budgetCategory.BudgetId ||
            categoryId != budgetCategory.CategoryId)
        {
            return BadRequest();
        }

        var existing = await _context.BudgetCategories
            .FirstOrDefaultAsync(bc =>
                bc.BudgetId == budgetId &&
                bc.CategoryId == categoryId &&
                bc.Budget!.UserId == userId &&
                bc.Category!.UserId == userId);

        if (existing == null)
        {
            return NotFound();
        }

        if (budgetCategory.BudgetAmount < 0)
        {
            ModelState.AddModelError(
                nameof(budgetCategory.BudgetAmount),
                "The budget amount cannot be negative.");
        }

        if (ModelState.IsValid)
        {
            // Only update the spending limit.
            existing.BudgetAmount = budgetCategory.BudgetAmount;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        await PopulateDropdowns(
            userId,
            budgetCategory.BudgetId,
            budgetCategory.CategoryId);

        return View(budgetCategory);
    }

    // GET: BudgetCategory/Delete
    public async Task<IActionResult> Delete(
        int budgetId,
        int categoryId)
    {
        var userId = GetUserId();

        var budgetCategory = await _context.BudgetCategories
            .Include(bc => bc.Budget)
            .Include(bc => bc.Category)
            .FirstOrDefaultAsync(bc =>
                bc.BudgetId == budgetId &&
                bc.CategoryId == categoryId &&
                bc.Budget!.UserId == userId &&
                bc.Category!.UserId == userId);

        if (budgetCategory == null)
        {
            return NotFound();
        }

        return View(budgetCategory);
    }

    // POST: BudgetCategory/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int budgetId,
        int categoryId)
    {
        var userId = GetUserId();

        var budgetCategory = await _context.BudgetCategories
            .FirstOrDefaultAsync(bc =>
                bc.BudgetId == budgetId &&
                bc.CategoryId == categoryId &&
                bc.Budget!.UserId == userId &&
                bc.Category!.UserId == userId);

        if (budgetCategory == null)
        {
            return NotFound();
        }

        _context.BudgetCategories.Remove(budgetCategory);

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
