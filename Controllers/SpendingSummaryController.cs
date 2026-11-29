
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalBudgetingAndFinanceApp.Services;

namespace PersonalBudgetingAndFinanceApp.Controllers;

// Requires authentication before accessing financial reports.
[Authorize]

// Prevents browsers from caching private financial reports.
[ResponseCache(
    Duration = 0,
    Location = ResponseCacheLocation.None,
    NoStore = true)]
public class SpendingSummaryController : Controller
{
    // Service responsible for financial calculations.
    private readonly ISpendingSummaryService _summaryService;

    // Constructor receives the service
    // through dependency injection.
    public SpendingSummaryController(
        ISpendingSummaryService summaryService)
    {
        _summaryService = summaryService;
    }

    /* ==========================================
                   SPENDING SUMMARY PAGE
       ========================================== */

    // GET: /SpendingSummary
    //
    // Optional query parameters:
    // startDate, endDate, period
    [HttpGet]
    public async Task<IActionResult> Index(
        DateOnly? startDate,
        DateOnly? endDate,
        string period = "monthly")
    {
        // Retrieve the currently authenticated user's ID.
        string? userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        // Reject requests without a valid user identifier.
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        // Reject malformed date parameters.
        if (!ModelState.IsValid)
        {
            return BadRequest(
                "One or more reporting parameters are invalid.");
        }

        // Retrieve today's date.
        DateOnly today = DateOnly.FromDateTime(
            DateTime.Today);

        // Default to the first day of the current month.
        DateOnly selectedStart = startDate ??
            new DateOnly(today.Year, today.Month, 1);

        // Default to the last day of the current month.
        DateOnly selectedEnd = endDate ??
            new DateOnly(
                today.Year,
                today.Month,
                DateTime.DaysInMonth(
                    today.Year, today.Month));

        // Normalize the selected reporting interval.
        period = period.Trim().ToLowerInvariant();

        // Validate the selected reporting interval.
        if (period is not
            ("daily" or "weekly" or "monthly" or "yearly"))
        {
            ModelState.AddModelError(
                string.Empty,
                "Please select a valid reporting period.");

            period = "monthly";
        }

        // Validate the selected date range.
        if (selectedStart > selectedEnd ||
            selectedEnd.DayNumber -
                selectedStart.DayNumber > 3653)
        {
            ModelState.AddModelError(
                string.Empty,
                "Select a valid date range of no more than 3654 days.");

            // Reset invalid dates to the current month.
            selectedStart = new DateOnly(
                today.Year, today.Month, 1);

            selectedEnd = new DateOnly(
                today.Year,
                today.Month,
                DateTime.DaysInMonth(
                    today.Year, today.Month));
        }

        // Generate the financial summary.
        var summary = await _summaryService
            .GetSummaryAsync(
                userId,
                selectedStart,
                selectedEnd,
                period);

        // Display the financial summary Razor view.
        return View(summary);
    }
}
