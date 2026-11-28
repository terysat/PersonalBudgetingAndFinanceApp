using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Repository responsible for managing savings goal records
// using Entity Framework Core.
public class DbSavingsGoalRepository : ISavingsGoalRepository
{
    // Database context used to access savings goal records.
    private readonly ApplicationDbContext _context;

    // Constructor receives the database context
    // through dependency injection.
    public DbSavingsGoalRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    /* ----------------------------------
                  CREATE
    ------------------------------------- */

    // Adds a new savings goal to the database.
    public async Task<SavingsGoal> CreateAsync(
        SavingsGoal savingsGoal)
    {
        // Add the new goal to the SavingsGoals table.
        await _context.SavingsGoals.AddAsync(savingsGoal);

        // Save the changes to the database.
        await _context.SaveChangesAsync();

        // Return the newly created savings goal.
        return savingsGoal;
    }

    /* ----------------------------------
                  READ ONE
    ------------------------------------- */

    // Retrieves one savings goal using the goal ID
    // and the ID of the user who owns the goal.
    public async Task<SavingsGoal?> ReadAsync(
        int Id, string UserId)
    {
        // Return the matching goal or null if it does not exist.
        // Checking UserId prevents unauthorized access.
        return await _context.SavingsGoals
            .AsNoTracking()
            .FirstOrDefaultAsync(g =>
                g.SavingsGoalId == Id &&
                g.UserId == UserId);
    }

    /* ----------------------------------
                  READ ALL
    ------------------------------------- */

    // Retrieves all savings goals belonging to the current user.
    public async Task<IEnumerable<SavingsGoal>> ReadAllAsync(
        string UserId)
    {
        // Filter goals by the owner's ID.
        // Sort the goals by their target dates.
        return await _context.SavingsGoals
            .AsNoTracking()
            .Where(g => g.UserId == UserId)
            .OrderBy(g => g.TargetDate)
            .ToListAsync();
    }

    /* ----------------------------------
                   UPDATE
    ------------------------------------- */

    // Updates an existing savings goal in the database.
    public async Task<SavingsGoal?> UpdateAsync(
        int OldId,
        string UserId,
        SavingsGoal savingsGoal)
    {
        // Find the existing savings goal belonging to the user.
        var existingGoal = await _context.SavingsGoals
            .FirstOrDefaultAsync(g =>
                g.SavingsGoalId == OldId &&
                g.UserId == UserId);

        // Handle missing savings goal records.
        if (existingGoal == null)
        {
            return null;
        }

        // Update the editable savings goal properties.
        existingGoal.GoalName = savingsGoal.GoalName;
        existingGoal.GoalAmount = savingsGoal.GoalAmount;
        existingGoal.TargetDate = savingsGoal.TargetDate;
        existingGoal.InitialAmount = savingsGoal.InitialAmount;
        existingGoal.GoalDescription =
            savingsGoal.GoalDescription;

        // The primary key and user ownership remain unchanged.

        // Save the updated information to the database.
        await _context.SaveChangesAsync();

        // Return the updated savings goal.
        return existingGoal;
    }

    /* ----------------------------------
                   DELETE
    ------------------------------------- */

    // Deletes an existing savings goal from the database.
    public async Task<bool> DeleteAsync(
        int Id, string UserId)
    {
        // Find the savings goal belonging to the current user.
        var existingGoal = await _context.SavingsGoals
            .FirstOrDefaultAsync(g =>
                g.SavingsGoalId == Id &&
                g.UserId == UserId);

        // Return false if the savings goal cannot be found.
        if (existingGoal == null)
        {
            return false;
        }

        // Remove the savings goal from the database context.
        _context.SavingsGoals.Remove(existingGoal);

        // Save the deletion to the database.
        await _context.SaveChangesAsync();

        // Return true to indicate successful deletion.
        return true;
    }
}