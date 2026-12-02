
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Models.DTOs;
using PersonalBudgetingAndFinanceApp.Models.Entities;
using PersonalBudgetingAndFinanceApp.Services;

namespace PersonalBudgetingAndFinanceApp.Controllers.Api;

// Requires authentication before accessing savings goals.
[Authorize]

// Enables REST API behavior and automatic validation.
[ApiController]

// Defines the base URL for the savings goal API.
[Route("api/savingsgoals")]
public class SavingsGoalApiController : ControllerBase
{
    // Database context used to manage savings goals.
    private readonly ApplicationDbContext _context;

    // Constructor receives the database context
    // through dependency injection.
    public SavingsGoalApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Retrieves the authenticated user's ID.
    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }

    // Converts a SavingsGoal entity into a response DTO.
    // Prevents exposing ownership and navigation properties.
    private static SavingsGoalResponseDto ToDto(SavingsGoal goal)
    {
        return new SavingsGoalResponseDto(
            goal.SavingsGoalId,
            goal.GoalName,
            goal.GoalAmount,
            goal.InitialAmount,
            goal.TargetDate,
            goal.GoalDescription
        );
    }

    /* ==========================================
                 GET COLLECTION
       ========================================== */

    // GET: api/savingsgoals
    // Retrieves all savings goals owned by the current user.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SavingsGoalResponseDto>>> GetAll()
    {
        // Retrieve the authenticated user's ID.
        string userId = GetUserId();

        // Retrieve only the goals belonging to this user.
        var goals = await _context.SavingsGoals
            .AsNoTracking()
            .Where(g => g.UserId == userId)
            .OrderBy(g => g.TargetDate)
            .ToListAsync();

        // Convert each savings goal into a response DTO.
        var results = goals.Select(ToDto).ToList();

        // Return HTTP 200 with the collection.
        return Ok(results);
    }

    /* ==========================================
                    GET ITEM
       ========================================== */

    // GET: api/savingsgoals/5
    // Retrieves one savings goal.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<SavingsGoalResponseDto>> GetById(int id)
    {
        // Retrieve the authenticated user's ID.
        string userId = GetUserId();

        // Locate the savings goal using its ID and owner ID.
        var goal = await _context.SavingsGoals
            .AsNoTracking()
            .FirstOrDefaultAsync(g =>
                g.SavingsGoalId == id &&
                g.UserId == userId);

        // Return HTTP 404 if the goal is missing
        // or belongs to another user.
        if (goal == null)
        {
            return NotFound();
        }

        // Return HTTP 200 with the requested goal.
        return Ok(ToDto(goal));
    }

    /* ==========================================
                       POST
       ========================================== */

    // POST: api/savingsgoals
    // Creates a new savings goal.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult<SavingsGoalResponseDto>> Create(
        [FromBody] SavingsGoalDto dto)
    {
        // Ensure the target date is in the future.
        if (!dto.TargetDate.HasValue ||
            dto.TargetDate.Value <= DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError(
                nameof(dto.TargetDate),
                "The target date must be in the future.");
        }

        // Return HTTP 400 if validation fails.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        // Create a new savings goal from the validated DTO.
        var goal = new SavingsGoal
        {
            GoalName = dto.GoalName.Trim(),
            GoalAmount = dto.GoalAmount,
            InitialAmount = dto.InitialAmount,
            TargetDate = dto.TargetDate!.Value,
            GoalDescription = dto.GoalDescription,

            // Assign the goal to the authenticated user.
            UserId = GetUserId()
        };

        // Add the savings goal to the database.
        _context.SavingsGoals.Add(goal);

        // Save the new goal permanently.
        await _context.SaveChangesAsync();

        // Return HTTP 201 Created.
        // Include the location of the newly created resource.
        return CreatedAtAction(
            nameof(GetById),
            new { id = goal.SavingsGoalId },
            ToDto(goal));
    }

    /* ==========================================
                        PUT
       ========================================== */

    // PUT: api/savingsgoals/5
    // Updates an existing savings goal.
    [HttpPut("{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] SavingsGoalDto dto)
    {

        // Ensure a valid target date was provided.
        if (!dto.TargetDate.HasValue ||
            dto.TargetDate.Value == default)
        {
            ModelState.AddModelError(
                nameof(dto.TargetDate),
                "Please enter a valid target date.");
        }


        // Return HTTP 400 if validation fails.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        // Retrieve the authenticated user's ID.
        string userId = GetUserId();

        // Locate the savings goal belonging to this user.
        var goal = await _context.SavingsGoals
            .FirstOrDefaultAsync(g =>
                g.SavingsGoalId == id &&
                g.UserId == userId);

        // Return HTTP 404 if the goal cannot be found.
        if (goal == null)
        {
            return NotFound();
        }

        // Update only the editable savings goal properties.
        goal.GoalName = dto.GoalName.Trim();
        goal.GoalAmount = dto.GoalAmount;
        goal.InitialAmount = dto.InitialAmount;
        goal.TargetDate = dto.TargetDate!.Value;
        goal.GoalDescription = dto.GoalDescription;

        // Preserve the original primary key and owner.

        // Save the updated goal information.
        await _context.SaveChangesAsync();

        // Return HTTP 204 No Content.
        return NoContent();
    }

    /* ==========================================
                      DELETE
       ========================================== */

    // DELETE: api/savingsgoals/5
    // Deletes an existing savings goal.
    [HttpDelete("{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        // Retrieve the authenticated user's ID.
        string userId = GetUserId();

        // Locate the savings goal belonging to this user.
        var goal = await _context.SavingsGoals
            .FirstOrDefaultAsync(g =>
                g.SavingsGoalId == id &&
                g.UserId == userId);

        // Return HTTP 404 if the goal cannot be found.
        if (goal == null)
        {
            return NotFound();
        }

        // Remove the savings goal from the database.
        // Related contributions are handled by the existing
        // required relationship and database cascade behavior.
        _context.SavingsGoals.Remove(goal);

        // Save the deletion permanently.
        await _context.SaveChangesAsync();

        // Return HTTP 204 No Content.
        return NoContent();
    }
}
