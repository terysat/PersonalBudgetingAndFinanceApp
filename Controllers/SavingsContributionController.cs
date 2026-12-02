using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PersonalBudgetingAndFinanceApp.Models.Entities;
using PersonalBudgetingAndFinanceApp.Services;

namespace PersonalBudgetingAndFinanceApp.Controllers;

// Require users to log in.
[Authorize]
[ResponseCache(
    Duration = 0,
    Location = ResponseCacheLocation.None,
    NoStore = true)]
public class SavingsContributionController : Controller
{
    private readonly ISavingsContributionRepository
        _repository;

    private readonly ISavingsGoalRepository
        _savingsGoalRepository;

    // Constructor with dependency injection.
    public SavingsContributionController(
        ISavingsContributionRepository repository,
        ISavingsGoalRepository savingsGoalRepository)
    {
        _repository = repository;

        _savingsGoalRepository = savingsGoalRepository;
    }

    // Retrieve the authenticated user's ID.
    private string GetUserId()
    {
        return User.FindFirstValue(
            ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException(
                "Authenticated user ID was not found.");
    }

    // Populate the savings goal dropdown.
    private async Task PopulateSavingsGoalsAsync(
        int? selectedGoalId = null)
    {
        var goals = await _savingsGoalRepository
            .ReadAllAsync(GetUserId());

        var goalList = goals
            .OrderBy(g => g.GoalName)
            .ToList();

        ViewBag.SavingsGoalId = new SelectList(
            goalList,
            nameof(SavingsGoal.SavingsGoalId),
            nameof(SavingsGoal.GoalName),
            selectedGoalId);

        ViewBag.HasSavingsGoals = goalList.Any();
    }

    // ==========================================
    // INDEX - READ ALL
    // ==========================================

    // GET: SavingsContribution
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var contributions =
            await _repository.ReadAllAsync(GetUserId());

        return View(contributions);
    }

    // ==========================================
    // DETAILS - READ ONE
    // ==========================================

    // GET: SavingsContribution/Details/5
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var contribution = await _repository
            .ReadAsync(id, GetUserId());

        if (contribution == null)
        {
            return NotFound();
        }

        return View(contribution);
    }

    // ==========================================
    // CREATE - GET
    // ==========================================

    // GET: SavingsContribution/Create
    // GET: SavingsContribution/Create?savingsGoalId=5
    [HttpGet]
    public async Task<IActionResult> Create(
        int? savingsGoalId)
    {
        string userId = GetUserId();

        // Verify the selected goal belongs to the user.
        if (savingsGoalId.HasValue)
        {
            var goal = await _savingsGoalRepository
                .ReadAsync(savingsGoalId.Value, userId);

            if (goal == null)
            {
                return NotFound();
            }
        }

        await PopulateSavingsGoalsAsync(savingsGoalId);

        var contribution = new SavingsContribution
        {
            SavingsGoalId = savingsGoalId ?? 0,

            ContributionDate =
                DateOnly.FromDateTime(DateTime.Today)
        };

        return View(contribution);
    }

    // ==========================================
    // CREATE - POST
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind(
            "SavingsGoalId," +
            "ContributionAmount," +
            "ContributionDate," +
            "ContributionDescription")]
        SavingsContribution contribution)
    {
        string userId = GetUserId();

        // Verify the selected savings goal.
        var goal = await _savingsGoalRepository
            .ReadAsync(contribution.SavingsGoalId, userId);

        if (goal == null)
        {
            ModelState.AddModelError(
                nameof(SavingsContribution.SavingsGoalId),
                "Please select a valid savings goal.");
        }

        // Redisplay invalid form information.
        if (!ModelState.IsValid)
        {
            await PopulateSavingsGoalsAsync(
                contribution.SavingsGoalId);

            return View(contribution);
        }

        // Save the contribution.
        var createdContribution =
            await _repository.CreateAsync(
                contribution,
                userId);

        if (createdContribution == null)
        {
            ModelState.AddModelError(
                string.Empty,
                "Unable to save the contribution. " +
                "Please verify the selected savings goal.");

            await PopulateSavingsGoalsAsync(
                contribution.SavingsGoalId);

            return View(contribution);
        }

        TempData["SuccessMessage"] =
            "Savings contribution added successfully.";

        return RedirectToAction(nameof(Index));
    }

    // ==========================================
    // EDIT - GET
    // ==========================================

    // GET: SavingsContribution/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var contribution = await _repository
            .ReadAsync(id, GetUserId());

        if (contribution == null)
        {
            return NotFound();
        }

        await PopulateSavingsGoalsAsync(
            contribution.SavingsGoalId);

        return View(contribution);
    }

    // ==========================================
    // EDIT - POST
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind(
            "SavingsGoalId," +
            "ContributionAmount," +
            "ContributionDate," +
            "ContributionDescription")]
        SavingsContribution contribution)
    {
        string userId = GetUserId();

        // Verify ownership of the existing contribution.
        var existingContribution =
            await _repository.ReadAsync(id, userId);

        if (existingContribution == null)
        {
            return NotFound();
        }

        // Preserve the contribution ID.
        contribution.SavingsContributionId = id;

        // Verify ownership of the selected savings goal.
        var goal = await _savingsGoalRepository
            .ReadAsync(contribution.SavingsGoalId, userId);

        if (goal == null)
        {
            ModelState.AddModelError(
                nameof(SavingsContribution.SavingsGoalId),
                "Please select a valid savings goal.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateSavingsGoalsAsync(
                contribution.SavingsGoalId);

            return View(contribution);
        }

        // Save the updated contribution.
        var updatedContribution =
            await _repository.UpdateAsync(
                id,
                userId,
                contribution);

        if (updatedContribution == null)
        {
            return NotFound();
        }

        TempData["SuccessMessage"] =
            "Savings contribution updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    // ==========================================
    // DELETE - GET
    // ==========================================

    // GET: SavingsContribution/Delete/5
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var contribution = await _repository
            .ReadAsync(id, GetUserId());

        if (contribution == null)
        {
            return NotFound();
        }

        return View(contribution);
    }

    // ==========================================
    // DELETE - POST
    // ==========================================

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        bool deleted = await _repository
            .DeleteAsync(id, GetUserId());

        if (!deleted)
        {
            return NotFound();
        }

        TempData["SuccessMessage"] =
            "Savings contribution deleted successfully.";

        return RedirectToAction(nameof(Index));
    }
}