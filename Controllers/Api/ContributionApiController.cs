
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Models.DTOs;
using PersonalBudgetingAndFinanceApp.Models.Entities;
using PersonalBudgetingAndFinanceApp.Services;

namespace PersonalBudgetingAndFinanceApp.Controllers.Api;

// Requires authentication before accessing contributions.
[Authorize]

// Enables REST API behavior and automatic validation.
[ApiController]

// Defines the base URL for contribution endpoints.
[Route("api/contributions")]
public class ContributionApiController : ControllerBase
{
    // Database context used to manage savings contributions.
    private readonly ApplicationDbContext _context;

    // Constructor receives the database context
    // through dependency injection.
    public ContributionApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Retrieves the authenticated user's ID.
    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }

    // Converts a contribution entity into a response DTO.
    private static SavingsContributionResponseDto ToDto(
        SavingsContribution contribution)
    {
        return new SavingsContributionResponseDto(
            contribution.SavingsContributionId,
            contribution.SavingsGoalId,
            contribution.ContributionAmount,
            contribution.ContributionDate,
            contribution.ContributionDescription ?? string.Empty
        );
    }

    // Returns a query containing only contributions
    // associated with savings goals owned by the user.
    private IQueryable<SavingsContribution> OwnedContributions(
        string userId)
    {
        return _context.SavingsContributions
            .Where(c =>
                c.SavingsGoal != null &&
                c.SavingsGoal.UserId == userId);
    }

    // Verifies that a savings goal exists and belongs
    // to the authenticated user.
    private async Task<bool> OwnsSavingsGoal(
        int savingsGoalId,
        string userId)
    {
        return await _context.SavingsGoals
            .AnyAsync(g =>
                g.SavingsGoalId == savingsGoalId &&
                g.UserId == userId);
    }

    /* ==========================================
                 GET COLLECTION
       ========================================== */

    // GET: api/contributions
    // Retrieves all contributions belonging to the user.
    //
    // Optional filter:
    // GET: api/contributions?savingsGoalId=5
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SavingsContributionResponseDto>>> GetAll(
        [FromQuery] int? savingsGoalId = null)
    {
        // Retrieve the authenticated user's ID.
        string userId = GetUserId();

        // Begin with contributions owned by this user.
        var query = OwnedContributions(userId)
            .AsNoTracking();

        // Apply an optional savings goal filter.
        if (savingsGoalId.HasValue)
        {
            // Verify that the requested goal belongs to the user.
            bool ownsGoal = await OwnsSavingsGoal(
                savingsGoalId.Value,
                userId);

            // Return HTTP 404 for missing or unauthorized goals.
            if (!ownsGoal)
            {
                return NotFound();
            }

            // Filter contributions by the requested goal ID.
            query = query.Where(c =>
                c.SavingsGoalId == savingsGoalId.Value);
        }

        // Retrieve the contributions from the database.
        var contributions = await query
            .OrderByDescending(c => c.ContributionDate)
            .ToListAsync();

        // Convert the contributions into response DTOs.
        var results = contributions.Select(ToDto).ToList();

        // Return HTTP 200 with the collection.
        return Ok(results);
    }

    /* ==========================================
                    GET ITEM
       ========================================== */

    // GET: api/contributions/5
    // Retrieves one savings contribution.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<SavingsContributionResponseDto>> GetById(
        int id)
    {
        // Retrieve the authenticated user's ID.
        string userId = GetUserId();

        // Locate the contribution through its owned savings goal.
        var contribution = await OwnedContributions(userId)
            .AsNoTracking()
            .FirstOrDefaultAsync(c =>
                c.SavingsContributionId == id);

        // Return HTTP 404 if the contribution cannot be accessed.
        if (contribution == null)
        {
            return NotFound();
        }

        // Return HTTP 200 with the requested contribution.
        return Ok(ToDto(contribution));
    }

    /* ==========================================
                       POST
       ========================================== */

    // POST: api/contributions
    // Creates a new contribution toward a savings goal.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult<SavingsContributionResponseDto>> Create(
        [FromBody] SavingsContributionDto dto)
    {
        // Return HTTP 400 for invalid input.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        // Retrieve the authenticated user's ID.
        string userId = GetUserId();

        // Verify that the destination savings goal exists
        // and belongs to the authenticated user.
        bool ownsGoal = await OwnsSavingsGoal(
            dto.SavingsGoalId,
            userId);

        // Prevent contributions to another user's savings goal.
        if (!ownsGoal)
        {
            return NotFound();
        }

        // Create a new savings contribution.
        var contribution = new SavingsContribution
        {
            SavingsGoalId = dto.SavingsGoalId,
            ContributionAmount = dto.ContributionAmount,
            ContributionDate = dto.ContributionDate!.Value,

            // The entity uses a non-nullable description.
            // Convert an omitted description to an empty string.
            ContributionDescription =
                dto.ContributionDescription?.Trim() ?? string.Empty
        };

        // Add the contribution to the database.
        _context.SavingsContributions.Add(contribution);

        // Save the new contribution permanently.
        await _context.SaveChangesAsync();

        // Return HTTP 201 Created with the resource location.
        return CreatedAtAction(
            nameof(GetById),
            new { id = contribution.SavingsContributionId },
            ToDto(contribution));
    }

    /* ==========================================
                        PUT
       ========================================== */

    // PUT: api/contributions/5
    // Updates an existing savings contribution.
    [HttpPut("{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] SavingsContributionDto dto)
    {
        // Return HTTP 400 for invalid input.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        // Retrieve the authenticated user's ID.
        string userId = GetUserId();

        // Find the existing contribution belonging to the user.
        var contribution = await OwnedContributions(userId)
            .FirstOrDefaultAsync(c =>
                c.SavingsContributionId == id);

        // Return HTTP 404 if the contribution cannot be accessed.
        if (contribution == null)
        {
            return NotFound();
        }

        // Verify ownership of the requested destination goal.
        // This prevents moving contributions to another user's goal.
        bool ownsGoal = await OwnsSavingsGoal(
            dto.SavingsGoalId,
            userId);

        // Return HTTP 404 if the destination goal is unavailable.
        if (!ownsGoal)
        {
            return NotFound();
        }

        // Update the permitted contribution properties.
        contribution.SavingsGoalId = dto.SavingsGoalId;
        contribution.ContributionAmount = dto.ContributionAmount;
        contribution.ContributionDate = dto.ContributionDate!.Value;
        contribution.ContributionDescription =
            dto.ContributionDescription?.Trim() ?? string.Empty;

        // Preserve the contribution's primary key.

        // Save the updated contribution.
        await _context.SaveChangesAsync();

        // Return HTTP 204 No Content.
        return NoContent();
    }

    /* ==========================================
                      DELETE
       ========================================== */

    // DELETE: api/contributions/5
    // Permanently deletes a savings contribution.
    [HttpDelete("{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        // Retrieve the authenticated user's ID.
        string userId = GetUserId();

        // Locate the contribution belonging to the user.
        var contribution = await OwnedContributions(userId)
            .FirstOrDefaultAsync(c =>
                c.SavingsContributionId == id);

        // Return HTTP 404 if the contribution cannot be found.
        if (contribution == null)
        {
            return NotFound();
        }

        // Remove the contribution from the database.
        _context.SavingsContributions.Remove(contribution);

        // Save the deletion permanently.
        await _context.SaveChangesAsync();

        // Return HTTP 204 No Content.
        return NoContent();
    }
}
