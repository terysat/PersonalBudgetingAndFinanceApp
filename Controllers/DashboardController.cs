using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalBudgetingAndFinanceApp.Services;

namespace PersonalBudgetingAndFinanceApp.Controllers;

// Controller for displaying the user's financial dashboard
// [Authorize] attribute ensures that only authenticated users can access the actions in this controller
[Authorize]
public class DashboardController : Controller
{
    // Dependency injection of IUserRepository
    private readonly IUserRepository _userRepo;

    // Constructor for DashboardController
    public DashboardController(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    /* ----------------------------------------
                        INDEX
    ------------------------------------------- */

    // Index - display the logged-in user's financial dashboard
    public async Task<IActionResult> Index()
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // If the user is not authenticated, challenge them to log in
        if (userId is null)
        {
            return Challenge();
        }

        // Get the user and their related financial records
        var user = await _userRepo.ReadAsync(userId);

        // Make sure the user exists
        if (user is null)
        {
            return NotFound();
        }

        // Return the dashboard view
        return View(user);
    }
}