using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Controllers;

// Controller for administrator functionality
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    // Dependency injection of UserManager
    private readonly UserManager<User> _userManager;

    // Constructor
    public AdminController(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    // Display all registered users
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users
            .OrderBy(u => u.LastName)
            .ThenBy(u => u.FirstName)
            .ToListAsync();

        return View(users);
    }
}