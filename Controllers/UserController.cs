using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalBudgetingAndFinanceApp.Models.Entities;
using PersonalBudgetingAndFinanceApp.Services;

namespace PersonalBudgetingAndFinanceApp.Controllers;

// Controller for managing the logged-in user's profile
// [Authorize] attribute ensures that only authenticated users can access the actions in this controller
[Authorize]
public class UserController : Controller
{
    
}