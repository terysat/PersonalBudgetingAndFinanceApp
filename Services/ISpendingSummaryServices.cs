
using PersonalBudgetingAndFinanceApp.Models.ViewModels;

namespace PersonalBudgetingAndFinanceApp.Services;

// Defines the operations required to generate
// spending summary reports.
public interface ISpendingSummaryService
{
    // Generates a financial report for the authenticated user
    // using the selected date range and reporting interval.
    Task<SpendingSummaryViewModel> GetSummaryAsync(
        string userId,
        DateOnly startDate,
        DateOnly endDate,
        string period);
}
