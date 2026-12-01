
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalBudgetingAndFinanceApp.Services;

namespace PersonalBudgetingAndFinanceApp.Controllers;

// Requires users to log in before viewing savings progress.
[Authorize]

// Prevents browsers from caching outdated financial information.
[ResponseCache(
    Duration = 0,
    Location = ResponseCacheLocation.None,
    NoStore = true)]
public class SavingsProgressController : Controller
{
    // Service used to retrieve calculated savings progress.
    private readonly ISavingsProgressService _progressService;

    // Constructor receives the savings progress service
    // through dependency injection.
    public SavingsProgressController(
        ISavingsProgressService progressService)
    {
        _progressService = progressService;
    }

    // Retrieves the currently authenticated user's ID.
    private string? GetUserId()
    {
        return User.FindFirstValue(
            ClaimTypes.NameIdentifier);
    }

    /*
                 SAVINGS PROGRESS INDEX
    */

    // GET: /SavingsProgress
    //
    // Displays progress for all savings goals
    // belonging to the authenticated user.
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        // Retrieve the authenticated user's ID.
        string? userId = GetUserId();

        // Reject the request if a valid user ID
        // cannot be determined.
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        // Retrieve the latest progress information
        // directly from the savings progress service.
        var progress = await _progressService
            .GetAllProgressAsync(userId);

        // Pass the calculated progress collection
        // to Views/SavingsProgress/Index.cshtml.
        return View(progress);
    }

    /* 
                SAVINGS PROGRESS DETAILS
     */

    // GET: /SavingsProgress/Details/5
    //
    // Displays detailed progress information
    // for one specific savings goal.
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        // Retrieve the authenticated user's ID.
        string? userId = GetUserId();

        // Reject requests without a valid user ID.
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        // Retrieve the requested savings goal progress.
        var progress = await _progressService
            .GetProgressAsync(id, userId);

        // Return HTTP 404 if the savings goal is missing
        // or belongs to another user.
        if (progress == null)
        {
            return NotFound();
        }

        // Pass the calculated progress information
        // to Views/SavingsProgress/Details.cshtml.
        return View(progress);
    }

/*
          AJAX SAVINGS PROGRESS
*/

[HttpGet]
public async Task<IActionResult> ProgressData()
{
    // Retrieve the authenticated user's ID.
    var userId = GetUserId();

    // Reject unauthorized requests.
    if (string.IsNullOrWhiteSpace(userId))
    {
        return Unauthorized();
    }

    // Retrieve current savings progress.
    var progress = await _progressService
        .GetAllProgressAsync(userId);

    // Identify the expected AJAX response.
    Response.Headers["X-Savings-Progress"] = "1";

    // Return only the savings progress content.
    return PartialView("_ProgressContent", progress);
}
}
