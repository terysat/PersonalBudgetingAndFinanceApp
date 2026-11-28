
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Models.DTOs;
using PersonalBudgetingAndFinanceApp.Models.Entities;
using PersonalBudgetingAndFinanceApp.Services;

namespace PersonalBudgetingAndFinanceApp.Controllers.Api;

// Requires users to authenticate before accessing income records.
[Authorize]

// Enables automatic request validation and API behavior.
[ApiController]

// Defines the base URL for all income endpoints.
[Route("api/income")]
public class IncomeApiController : ControllerBase
{
    // Database context used to access income records.
    private readonly ApplicationDbContext _context;

    // Constructor receives the database context
    // through dependency injection.
    public IncomeApiController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Retrieves the authenticated user's unique ID.
    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }

    // Converts an Income entity into a response DTO.
    // Prevents exposing protected entity properties.
    private static IncomeResponseDto ToDto(Income income)
    {
        return new IncomeResponseDto(
            income.IncomeId,
            income.IncomeAmount,
            income.IncomeSource,
            income.IncomeDate,
            income.IncomeDescription
        );
    }

    /* ==========================================
                 GET COLLECTION
       ========================================== */

    // GET: api/income
    // Retrieves all income records belonging to the current user.
    [HttpGet]
    public async Task<ActionResult<IEnumerable<IncomeResponseDto>>> GetAll()
    {
        // Retrieve the authenticated user's ID.
        string userId = GetUserId();

        // Retrieve only income records owned by this user.
        var incomes = await _context.Incomes
            .AsNoTracking()
            .Where(i => i.UserId == userId)
            .OrderByDescending(i => i.IncomeDate)
            .ToListAsync();

        // Convert the entities into response DTOs.
        var results = incomes.Select(ToDto).ToList();

        // Return HTTP 200 with the collection.
        // An empty collection is returned if no records exist.
        return Ok(results);
    }

    /* ==========================================
                    GET ITEM
       ========================================== */

    // GET: api/income/5
    // Retrieves a specific income record.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<IncomeResponseDto>> GetById(int id)
    {
        // Retrieve the authenticated user's ID.
        string userId = GetUserId();

        // Search using both the income ID and owner ID.
        var income = await _context.Incomes
            .AsNoTracking()
            .FirstOrDefaultAsync(i =>
                i.IncomeId == id &&
                i.UserId == userId);

        // Return HTTP 404 if the record is missing
        // or belongs to another user.
        if (income == null)
        {
            return NotFound();
        }

        // Return HTTP 200 with the requested record.
        return Ok(ToDto(income));
    }

    /* ==========================================
                      POST
       ========================================== */

    // POST: api/income
    // Creates a new income record.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult<IncomeResponseDto>> Create(
        [FromBody] IncomeDto dto)
    {
        // Return HTTP 400 if the request is invalid.
        // ApiController also performs automatic validation.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        // Create a new income entity using validated input.
        var income = new Income
        {
            IncomeAmount = dto.IncomeAmount,
            IncomeSource = dto.IncomeSource.Trim(),
            IncomeDate = dto.IncomeDate!.Value,
            IncomeDescription = dto.IncomeDescription,

            // Assign ownership using the authenticated user.
            // Never accept UserId directly from the client.
            UserId = GetUserId()
        };

        // Add the new income record to the database.
        _context.Incomes.Add(income);

        // Save the changes permanently.
        await _context.SaveChangesAsync();

        // Return HTTP 201 Created.
        // Include the URL and information for the new record.
        return CreatedAtAction(
            nameof(GetById),
            new { id = income.IncomeId },
            ToDto(income));
    }

    /* ==========================================
                       PUT
       ========================================== */

    // PUT: api/income/5
    // Updates an existing income record.
    [HttpPut("{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] IncomeDto dto)
    {
        // Return HTTP 400 for invalid input.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        // Retrieve the authenticated user's ID.
        string userId = GetUserId();

        // Locate the record belonging to the current user.
        var income = await _context.Incomes
            .FirstOrDefaultAsync(i =>
                i.IncomeId == id &&
                i.UserId == userId);

        // Return HTTP 404 if the record cannot be accessed.
        if (income == null)
        {
            return NotFound();
        }

        // Update only the permitted properties.
        income.IncomeAmount = dto.IncomeAmount;
        income.IncomeSource = dto.IncomeSource.Trim();
        income.IncomeDate = dto.IncomeDate!.Value;
        income.IncomeDescription = dto.IncomeDescription;

        // The primary key and owner remain unchanged.

        // Save the updated income information.
        await _context.SaveChangesAsync();

        // Return HTTP 204 No Content.
        return NoContent();
    }

    /* ==========================================
                     DELETE
       ========================================== */

    // DELETE: api/income/5
    // Permanently deletes an existing income record.
    [HttpDelete("{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        // Retrieve the authenticated user's ID.
        string userId = GetUserId();

        // Locate the income record belonging to this user.
        var income = await _context.Incomes
            .FirstOrDefaultAsync(i =>
                i.IncomeId == id &&
                i.UserId == userId);

        // Return HTTP 404 if the record does not exist
        // or belongs to another user.
        if (income == null)
        {
            return NotFound();
        }

        // Remove the income record from the database.
        _context.Incomes.Remove(income);

        // Save the deletion permanently.
        await _context.SaveChangesAsync();

        // Return HTTP 204 No Content.
        return NoContent();
    }
}
