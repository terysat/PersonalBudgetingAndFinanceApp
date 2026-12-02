using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalBudgetingAndFinanceApp.Models.Entities;
using PersonalBudgetingAndFinanceApp.Services;

namespace PersonalBudgetingAndFinanceApp.Controllers;

// Requires users to sign in before accessing savings goals.
[Authorize]
public class SavingsGoalController : Controller
{
    // Repository used to perform savings goal operations.
    private readonly ISavingsGoalRepository _repository;

    // Constructor receives the savings goal repository
    // through dependency injection.
    public SavingsGoalController(
        ISavingsGoalRepository savingsGoalRepository)
    {
    _repository = savingsGoalRepository;
    }

    // Retrieves the ID of the currently authenticated user.
    // The user ID comes from Identity, not from a form.
    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }

    // ==========================================
    // INDEX - READ ALL
    // ==========================================

    // GET: SavingsGoal
    // Displays all savings goals belonging to the user.
    public async Task<IActionResult> Index()
    {
        // Retrieve the authenticated user's ID.
        string userId = GetUserId();

        // Retrieve all savings goals belonging to that user.
        var savingsGoals = await _repository.ReadAllAsync(userId);

        // Pass the collection to the Index view.
        return View(savingsGoals);
    }

    // ==========================================
    // DETAILS - READ ONE
    // ==========================================

    // GET: SavingsGoal/Details/5
    // Displays information about one savings goal.
    public async Task<IActionResult> Details(int id)
    {
        // Retrieve the requested savings goal.
        var savingsGoal =
            await _repository.ReadAsync(id, GetUserId());

        // Return HTTP 404 if the goal does not exist
        // or belongs to another user.
        if (savingsGoal == null)
        {
            return NotFound();
        }

        // Display the Details view.
        return View(savingsGoal);
    }

    // ==========================================
    // CREATE - GET
    // ==========================================

    // GET: SavingsGoal/Create
    // Displays the form used to create a savings goal.
    [HttpGet]
    public IActionResult Create()
    {
        // Initialize a new goal with today's date.
        var savingsGoal = new SavingsGoal
        {
            // Default the target date to one month from today
            TargetDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(1))
        };

        // Display the Create view.
        return View(savingsGoal);
    }

    // ==========================================
    // CREATE - POST
    // ==========================================

    // POST: SavingsGoal/Create
    // Validates and saves the submitted savings goal.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("GoalName,GoalAmount,InitialAmount,TargetDate,GoalDescription")]
        SavingsGoal savingsGoal)
    {
        // Ensure the target date is in the future
        if (savingsGoal.TargetDate <= DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError(
                nameof(SavingsGoal.TargetDate),
                "The target date must be in the future.");
        }
        
        // Check whether the submitted data is valid.
        if (!ModelState.IsValid)
        {
            // Redisplay the form with validation messages.
            return View(savingsGoal);
        }

        // Assign ownership to the authenticated user.
        savingsGoal.UserId = GetUserId();

        // Remove unnecessary spaces from the goal name.
        savingsGoal.GoalName = savingsGoal.GoalName.Trim();

        // Save the new goal using the repository.
        await _repository.CreateAsync(savingsGoal);

        // Return the user to the savings goal list.
        return RedirectToAction(nameof(Index));
    }

    // ==========================================
    // EDIT - GET
    // ==========================================

    // GET: SavingsGoal/Edit/5
    // Displays the form used to edit an existing goal.
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        // Retrieve the existing savings goal.
        var savingsGoal =
            await _repository.ReadAsync(id, GetUserId());

        // Handle a missing or unauthorized record.
        if (savingsGoal == null)
        {
            return NotFound();
        }

        // Display the Edit view with the existing values.
        return View(savingsGoal);
    }

    // ==========================================
    // EDIT - POST
    // ==========================================

    // POST: SavingsGoal/Edit/5
    // Validates and saves changes to an existing goal.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("GoalName,GoalAmount,InitialAmount,TargetDate,GoalDescription")]
        SavingsGoal savingsGoal)
    {
        // Retrieve the authenticated user's ID.
        string userId = GetUserId();

        // Verify that the requested goal exists
        // and belongs to the authenticated user.
        var existingGoal =
            await _repository.ReadAsync(id, userId);

        if (existingGoal == null)
        {
            return NotFound();
        }

        // Preserve the goal ID if validation fails.
        savingsGoal.SavingsGoalId = id;

        // Check the submitted values for validation errors.
        if (!ModelState.IsValid)
        {
            return View(savingsGoal);
        }

        // Remove unnecessary spaces from the goal name.
        savingsGoal.GoalName = savingsGoal.GoalName.Trim();

        // Update the goal through the repository.
        var updatedGoal = await _repository.UpdateAsync(
            id, userId, savingsGoal);

        // Handle a goal that no longer exists.
        if (updatedGoal == null)
        {
            return NotFound();
        }

        // Return the user to the savings goal list.
        return RedirectToAction(nameof(Index));
    }

    // ==========================================
    // DELETE - GET
    // ==========================================

    // GET: SavingsGoal/Delete/5
    // Displays the deletion confirmation page.
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        // Retrieve the goal selected for deletion.
        var savingsGoal = await _repository.ReadAsync(id, GetUserId());

        // Return HTTP 404 if the record cannot be found.
        if (savingsGoal == null)
        {
            return NotFound();
        }

        // Display the Delete confirmation view.
        return View(savingsGoal);
    }

    // ==========================================
    // DELETE - POST
    // ==========================================

    // POST: SavingsGoal/Delete/5
    // Permanently deletes the confirmed savings goal.
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        // Attempt to delete the selected savings goal.
        bool deleted = await _repository.DeleteAsync(id, GetUserId());

        // Return HTTP 404 if the record no longer exists.
        if (!deleted)
        {
            return NotFound();
        }

        // Return the user to the updated savings goal list.
        return RedirectToAction(nameof(Index));
    }
}
