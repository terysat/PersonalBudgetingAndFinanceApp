using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalBudgetingAndFinanceApp.Models.Entities;
using PersonalBudgetingAndFinanceApp.Services;

namespace PersonalBudgetingAndFinanceApp.Controllers;

[Authorize]
public class IncomeController : Controller
{
    private readonly IIncomeRepository _incomeRepository;

    public IncomeController(IIncomeRepository incomeRepository)
    {
        _incomeRepository = incomeRepository;
    }

    // Get the currently signed-in user's ID.
    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }

    // GET: Income
    public async Task<IActionResult> Index()
    {
        string userId = GetUserId();

        var incomes = await _incomeRepository.ReadAllAsync(userId);

        return View(incomes);
    }

    // GET: Income/Details/5
    public async Task<IActionResult> Details(int id)
    {
        string userId = GetUserId();

        var income = await _incomeRepository.ReadAsync(id, userId);

        if (income == null)
        {
            return NotFound();
        }

        return View(income);
    }

    // GET: Income/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Income/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Income income)
    {
        // Get the logged-in user's ID
        var userId = GetUserId();

        // Assign the logged-in user's ID
        income.UserId = userId;

        // Remove any previous validation error for UserId
        ModelState.Remove("UserId");

        // Check if submitted information is valid
        if (!ModelState.IsValid)
        {
            return View(income);
        }

        // Save the income
        await _incomeRepository.CreateAsync(income);

        // Redirect to Index
        return RedirectToAction(nameof(Index));
    }

    // GET: Income/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        string userId = GetUserId();

        var income = await _incomeRepository.ReadAsync(id, userId);

        if (income == null)
        {
            return NotFound();
        }

        return View(income);
    }

    // POST: Income/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("IncomeAmount,IncomeSource,IncomeDate,IncomeDescription")]
        Income income)
    {
        string userId = GetUserId();

        if (!ModelState.IsValid)
        {
            income.IncomeId = id;
            return View(income);
        }

        var updatedIncome = await _incomeRepository.UpdateAsync(
            id,
            userId,
            income);

        if (updatedIncome == null)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Income/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        string userId = GetUserId();

        var income = await _incomeRepository.ReadAsync(id, userId);

        if (income == null)
        {
            return NotFound();
        }

        return View(income);
    }

    // POST: Income/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        string userId = GetUserId();

        bool deleted = await _incomeRepository.DeleteAsync(id, userId);

        if (!deleted)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }
}
