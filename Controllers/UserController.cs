using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalBudgetingAndFinanceApp.Models.Entities;
using PersonalBudgetingAndFinanceApp.Services;
using PersonalBudgetingAndFinanceApp.Models.ViewModels;

namespace PersonalBudgetingAndFinanceApp.Controllers;

// Controller for managing the logged-in user's profile
// [Authorize] attribute ensures that only authenticated users can access the actions in this controller
[Authorize]
public class UserController : Controller
{
    // Dependency injection of IUserRepository
    private readonly IUserRepository _userRepo;

    // Constructor for UserController
    public UserController(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    /* ----------------------------------------
                        INDEX
    ------------------------------------------- */

    // Index - redirect to the user's profile
    public IActionResult Index()
    {
        return RedirectToAction("Details");
    }

    /* ----------------------------------------
                        DETAILS
    ------------------------------------------- */

    // Details - display the logged-in user's information
    public async Task<IActionResult> Details()
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // If the user is not authenticated, challenge them to log in
        if (userId is null)
        {
            return Challenge();
        }

        // Get the user by ID
        var user = await _userRepo.ReadAsync(userId);

        // Make sure the user exists
        if (user is null)
        {
            return NotFound();
        }

        // Return the user's profile information
        return View(user);
    }

    /* ----------------------------------------
                        CREATE
    ------------------------------------------- */

    // User creation is handled by ASP.NET Core Identity

    
    /* ----------------------------------------
                        EDIT
    ------------------------------------------- */

    // GET: /User/Edit - display the form to edit the user
    // [HttpGet] attribute indicates that this action responds to GET requests
    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // If the user is not authenticated, challenge them to log in
        if (userId is null)
        {
            return Challenge();
        }

        // Get the user by ID
        var user = await _userRepo.ReadAsync(userId);

        // Make sure the user exists
        if (user is null)
        {
            return NotFound();
        }

        // Create a ViewModel containing only the editable information
        var model = new EditUserViewModel
        {
            FirstName = user.FirstName,
            MiddleName = user.MiddleName,
            LastName = user.LastName
        };

        // Return the Edit view with the ViewModel
        return View(model);
    }


    
    // POST: /User/Edit - handle the form submission
    // [HttpPost] attribute indicates that this action responds to POST requests
    // [ValidateAntiForgeryToken] helps prevent CSRF attacks
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditUserViewModel model)
    {
        // Get the logged-in user's ID
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        // Make sure the user is authenticated
        if (userId is null)
        {
            return Challenge();
        }

        // Check if submitted information is valid
        if (!ModelState.IsValid)
        {
            // Return the view with the ViewModel to display validation errors
            return View(model);
        }

        // Create a User object with the updated profile information
        var user = new User
        {
            FirstName = model.FirstName,
            MiddleName = model.MiddleName,
            LastName = model.LastName
        };

        try
        {
            // Update the existing user using the repository
            var updated = await _userRepo.UpdateAsync(userId, user);

            // Make sure the user was updated successfully
            if (updated is null)
            {
                return NotFound();
            }
        }
        catch (InvalidOperationException)
        {
            // Display an error if the update fails
            ModelState.AddModelError(
                string.Empty,
                "Unable to update your profile");

            // Return the ViewModel to display the error
            return View(model);
        }

        // Redirect to the user's profile
        return RedirectToAction("Details", "User");
    }


    /* ----------------------------------------
                        DELETE
    ------------------------------------------- */

    // User deletion is handled by ASP.NET Core Identity

}