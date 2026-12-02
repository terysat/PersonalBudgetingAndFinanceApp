using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalBudgetingAndFinanceApp.Services;

namespace PersonalBudgetingAndFinanceApp.Controllers;

[Authorize]
[ResponseCache(
    Duration = 0,
    Location = ResponseCacheLocation.None,
    NoStore = true)]
public class SpendingInsightsController : Controller
{
    private readonly SpendingInsightsService
        _spendingInsightsService;

    public SpendingInsightsController(
        SpendingInsightsService spendingInsightsService)
    {
        _spendingInsightsService =
            spendingInsightsService;
    }

    // GET: /SpendingInsights
    // GET: /SpendingInsights?month=11&year=2026
    [HttpGet]
    public async Task<IActionResult> Index(
        int? month,
        int? year)
    {
        string? userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(
                "Invalid reporting parameters.");
        }

        DateTime today = DateTime.Today;

        int selectedMonth = month ?? today.Month;

        int selectedYear = year ?? today.Year;

        if (selectedMonth < 1 ||
            selectedMonth > 12 ||
            selectedYear < 2000 ||
            selectedYear > today.Year)
        {
            return BadRequest(
                "Please select a valid month and year.");
        }

        DateOnly reportMonth = new DateOnly(
            selectedYear,
            selectedMonth,
            1);

        DateOnly currentMonth = new DateOnly(
            today.Year,
            today.Month,
            1);

        if (reportMonth > currentMonth)
        {
            return BadRequest(
                "Future reporting months are not allowed.");
        }

        var model = await _spendingInsightsService
            .GetInsightsAsync(
                userId,
                reportMonth);

        return View(model);
    }
}