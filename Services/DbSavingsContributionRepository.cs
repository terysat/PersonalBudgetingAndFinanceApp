using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

public class DbSavingsContributionRepository
    : ISavingsContributionRepository
{
    private readonly ApplicationDbContext _context;

    // Constructor with dependency injection.
    public DbSavingsContributionRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    // ==========================================
    // CREATE
    // ==========================================

    public async Task<SavingsContribution?> CreateAsync(
        SavingsContribution savingsContribution,
        string userId)
    {
        // Verify that the selected goal belongs to the user.
        bool goalExists = await _context.SavingsGoals
            .AnyAsync(g =>
                g.SavingsGoalId ==
                    savingsContribution.SavingsGoalId &&
                g.UserId == userId);

        if (!goalExists)
        {
            return null;
        }

        // Create a new contribution using allowed fields.
        var contribution = new SavingsContribution
        {
            SavingsGoalId =
                savingsContribution.SavingsGoalId,

            ContributionAmount =
                savingsContribution.ContributionAmount,

            ContributionDate =
                savingsContribution.ContributionDate,

            ContributionDescription =
                savingsContribution.ContributionDescription
                    ?.Trim() ?? string.Empty
        };

        await _context.SavingsContributions
            .AddAsync(contribution);

        await _context.SaveChangesAsync();

        return contribution;
    }

    // ==========================================
    // READ ONE
    // ==========================================

    public async Task<SavingsContribution?> ReadAsync(
        int id,
        string userId)
    {
        return await _context.SavingsContributions
            .AsNoTracking()
            .Include(c => c.SavingsGoal)
            .FirstOrDefaultAsync(c =>
                c.SavingsContributionId == id &&
                c.SavingsGoal != null &&
                c.SavingsGoal.UserId == userId);
    }

    // ==========================================
    // READ ALL
    // ==========================================

    public async Task<IEnumerable<SavingsContribution>>
        ReadAllAsync(string userId)
    {
        return await _context.SavingsContributions
            .AsNoTracking()
            .Include(c => c.SavingsGoal)
            .Where(c =>
                c.SavingsGoal != null &&
                c.SavingsGoal.UserId == userId)
            .OrderByDescending(c => c.ContributionDate)
            .ThenByDescending(c => c.SavingsContributionId)
            .ToListAsync();
    }

    // ==========================================
    // UPDATE
    // ==========================================

    public async Task<SavingsContribution?> UpdateAsync(
        int oldId,
        string userId,
        SavingsContribution savingsContribution)
    {
        // Retrieve the existing contribution.
        var existingContribution =
            await _context.SavingsContributions
                .Include(c => c.SavingsGoal)
                .FirstOrDefaultAsync(c =>
                    c.SavingsContributionId == oldId &&
                    c.SavingsGoal != null &&
                    c.SavingsGoal.UserId == userId);

        if (existingContribution == null)
        {
            return null;
        }

        // Verify ownership of the newly selected goal.
        bool goalExists = await _context.SavingsGoals
            .AnyAsync(g =>
                g.SavingsGoalId ==
                    savingsContribution.SavingsGoalId &&
                g.UserId == userId);

        if (!goalExists)
        {
            return null;
        }

        // Update the allowed contribution fields.
        existingContribution.SavingsGoalId =
            savingsContribution.SavingsGoalId;

        existingContribution.ContributionAmount =
            savingsContribution.ContributionAmount;

        existingContribution.ContributionDate =
            savingsContribution.ContributionDate;

        existingContribution.ContributionDescription =
            savingsContribution.ContributionDescription
                ?.Trim() ?? string.Empty;

        // Save the updated contribution.
        await _context.SaveChangesAsync();

        return existingContribution;
    }

    // ==========================================
    // DELETE
    // ==========================================

    public async Task<bool> DeleteAsync(
        int id,
        string userId)
    {
        // Retrieve the contribution belonging to the user.
        var contribution =
            await _context.SavingsContributions
                .Include(c => c.SavingsGoal)
                .FirstOrDefaultAsync(c =>
                    c.SavingsContributionId == id &&
                    c.SavingsGoal != null &&
                    c.SavingsGoal.UserId == userId);

        if (contribution == null)
        {
            return false;
        }

        // Remove the contribution.
        _context.SavingsContributions.Remove(contribution);

        await _context.SaveChangesAsync();

        return true;
    }
}