using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Repository for User entity
public class DbUserRepository: IUserRepository
{
    // Dependency injection of UserManager and ApplicationDbContext
    private readonly UserManager<User> _userManager;
    private readonly ApplicationDbContext _context; 

    // Constructor for DbUserRepository
    public DbUserRepository(UserManager<User> userManager, ApplicationDbContext context)
    {
        // Assign the injected ApplicationDbContext to the private field
        _userManager = userManager;
        _context = context;
    }

    // Read one User by their Identity ID
    public async Task<User?> ReadAsync (string id)
    {
        // Load the user and their related financial records
        return await _context.Users
            .AsNoTracking()
            .AsSplitQuery()
            .Include(u => u.Incomes)
            .Include(u => u.Expenses)
            .Include(u => u.Budgets)
            .Include(u => u.SavingsGoals)
            .Include(u => u.Categories)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    // Read all Users
    // Intended for authorized administrative use
    public async Task<IEnumerable<User>> ReadAllAsync()
    {
        // Use Include to load related User and Category entities for all users
        return await _context.Users
            .AsNoTracking()
            .ToListAsync();
    }

    // Update User
    public async Task<User?> UpdateAsync(string id, User user)
    {
        // Find the existing user by its ID
        var existing = await _userManager.FindByIdAsync(id);

        // If the user does not exist, return null
        if (existing is null)
        {
            return null;
        }

        // Update the properties of the existing user with the new values
        existing.FirstName = user.FirstName;
        existing.MiddleName = user.MiddleName;
        existing.LastName = user.LastName;

        // Save changes to the database and return the updated user
        var result = await _userManager.UpdateAsync(existing);

        // Check if the update was successful
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        // Return the updated user
        return existing;
    }

}