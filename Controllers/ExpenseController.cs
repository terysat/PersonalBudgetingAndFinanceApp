using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PersonalBudgetingAndFinanceApp.Models.Entities;
using PersonalBudgetingAndFinanceApp.Services;

namespace PersonalBudgetingAndFinanceApp.Controllers;

[Authorize]
public class ExpenseController : Controller
{
    private readonly IExpenseRepository _expenseRepo;
    private readonly ICategoryRepository _categoryRepo;
    // private readonly IUserRepository _userRepo;

    public ExpenseController(
        IExpenseRepository expenseRepo,
        ICategoryRepository categoryRepo)
    {
        _expenseRepo = expenseRepo;
        _categoryRepo = categoryRepo;
    }

    // Index
    public async Task<IActionResult> Index()
    {
        var expenses = await _expenseRepo.ReadAllAsync();
        return View(expenses);
    }

    // Details
    public async Task<IActionResult> Details(int Id)
    {
        var expense = await _expenseRepo.ReadAsync(Id);
        if (expense is null)
        {
            return NotFound();
        }

        return View(expense);
    }

    // GET: /Expense/Create
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var categories = await _categoryRepo.ReadAllAsync();
        ViewData["categories"] = categories;
        return View();
    }

    // POST: /Expense/Create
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

        // UserId was assigned after model binding,
        // so clear any previouus validation error for it
        ModelState.Remove("UserId");

        if (!ModelState.IsValid)
        {
            // Reload categories for the dropdown
            var categories = await _categoryRepo.ReadAllAsync();

            ViewData["categories"] = categories;

            return View(expense);
        }

        // Save the expense using _expenseRepo.CreateAsync()
        await _expenseRepo.CreateAsync(expense);

        // Redirect to Index
        return RedirectToAction("Index", "Users");
    }

    // GET: /Expense/Edit
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var expense = await _expenseRepo.ReadAsync(id);
        if (expense is null)
        {
            return NotFound();
        }

        return View(expense);
    }

    // // POST: /Expense/Edit
    // [HttpPost]
    // public async Task<IActionResult> Edit(
    //     int id,
    //     Expense expense)
    // {
    //     if (id != expense.ExpenseId)
    //     {
    //         return NotFound();
    //     }

    //     var updated = await _expenseRepo.UpdateAsync(id, expense);

    //     if (updated is null)
    //     {
    //         return NotFound();
    //     }

        
    // }

}