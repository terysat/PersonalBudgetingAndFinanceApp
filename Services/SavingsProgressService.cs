
using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Models.Entities;
using PersonalBudgetingAndFinanceApp.Models.ViewModels;

namespace PersonalBudgetingAndFinanceApp.Services;

// Provides calculated savings progress information.
//
// This service retrieves current database records
// whenever progress is requested.
//
// Progress values are not permanently stored,
// preventing outdated calculations after edits or deletes.
public class SavingsProgressService : ISavingsProgressService
{
    // Database context used to retrieve savings information.
    private readonly ApplicationDbContext _context;

    // Constructor receives the database context
    // through dependency injection.
    public SavingsProgressService(
        ApplicationDbContext context)
    {
        _context = context;
    }

    /* ==========================================
              RETRIEVE ALL SAVINGS PROGRESS
       ========================================== */

    // Retrieves progress for all savings goals
    // belonging to the specified user.
    public async Task<List<SavingsProgressViewModel>>
        GetAllProgressAsync(string userId)
    {
        // Prevent queries without a valid user ID.
        if (string.IsNullOrWhiteSpace(userId))
        {
            return new List<SavingsProgressViewModel>();
        }

        // Retrieve only savings goals owned by this user.
        //
        // Include loads the related contribution records.
        //
        // AsNoTracking improves read-only query performance
        // and avoids unnecessary entity tracking.
        var goals = await _context.SavingsGoals
            .AsNoTracking()
            .Where(goal => goal.UserId == userId)
            .Include(goal => goal.SavingsContributions)
            .OrderBy(goal => goal.TargetDate)
            .ThenBy(goal => goal.GoalName)
            .ToListAsync();

        // Convert each savings goal into a progress ViewModel.
        //
        // An empty collection is returned when the user
        // has not created any savings goals.
        return goals
            .Select(BuildProgress)
            .ToList();
    }

    /* ==========================================
               RETRIEVE ONE SAVINGS GOAL
       ========================================== */

    // Retrieves progress for one specific savings goal.
    public async Task<SavingsProgressViewModel?>
        GetProgressAsync(
            int savingsGoalId,
            string userId)
    {
        // Reject invalid identifiers.
        if (savingsGoalId <= 0 ||
            string.IsNullOrWhiteSpace(userId))
        {
            return null;
        }

        // Locate the savings goal using both its ID
        // and the authenticated user's ID.
        //
        // This prevents users from viewing the progress
        // of another user's savings goals.
        var goal = await _context.SavingsGoals
            .AsNoTracking()
            .Include(goal => goal.SavingsContributions)
            .FirstOrDefaultAsync(goal =>
                goal.SavingsGoalId == savingsGoalId &&
                goal.UserId == userId);

        // Return null when the goal is missing
        // or belongs to another user.
        if (goal == null)
        {
            return null;
        }

        // Build and return the calculated progress information.
        return BuildProgress(goal);
    }

    /* ==========================================
                CALCULATE SAVINGS PROGRESS
       ========================================== */

    // Converts a SavingsGoal entity into a progress ViewModel.
    private static SavingsProgressViewModel BuildProgress(
        SavingsGoal goal)
    {
        // Retrieve the contribution collection.
        //
        // If no contributions exist, use an empty collection
        // to prevent null-reference errors.
        var contributions =
            goal.SavingsContributions
            ?? new List<SavingsContribution>();

        // Calculate the sum of all contribution amounts.
        //
        // This calculation runs in memory after EF Core
        // retrieves the records, avoiding SQLite decimal
        // aggregation compatibility issues.
        //
        // Sum returns zero when the collection is empty.
        decimal totalContributed = contributions
            .Sum(contribution =>
                contribution.ContributionAmount);

        // Convert contribution entities into ViewModels.
        //
        // Display the most recent contributions first.
        var contributionModels = contributions
            .OrderByDescending(contribution =>
                contribution.ContributionDate)
            .ThenByDescending(contribution =>
                contribution.SavingsContributionId)
            .Select(contribution =>
                new SavingsContributionViewModel
                {
                    SavingsContributionId =
                        contribution.SavingsContributionId,

                    ContributionAmount =
                        contribution.ContributionAmount,

                    ContributionDate =
                        contribution.ContributionDate,

                    ContributionDescription =
                        contribution.ContributionDescription
                        ?? string.Empty
                })
            .ToList();

        // Return the complete savings progress ViewModel.
        //
        // RemainingAmount, TotalSaved, PercentComplete,
        // and Status are calculated automatically
        // by the ViewModel properties.
        return new SavingsProgressViewModel
        {
            SavingsGoalId = goal.SavingsGoalId,

            GoalName = goal.GoalName,

            GoalDescription = goal.GoalDescription,

            GoalAmount = goal.GoalAmount,

            InitialAmount = goal.InitialAmount,

            TargetDate = goal.TargetDate,

            TotalContributed = totalContributed,

            ContributionCount = contributions.Count,

            Contributions = contributionModels
        };
    }
}
