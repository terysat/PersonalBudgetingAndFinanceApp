using Microsoft.EntityFrameworkCore;
using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Repository for User entity
public class DbUserRespository: IUserRepository
{
    // Dependency injection of ApplicationDbContext
    private readonly ApplicationDbContext _context; 

    // Constructor for DbUserRepository
    public DbUserRespository(ApplicationDbContext context)
    {
        // Assign the injected ApplicationDbContext to the private field
        _context = context;
    }

    // Create User
    public async Task<User> CreateAsync (User user)
    {
        // Add the new user to the DbSet and save changes
        _context.Users.Add(user);
        // Save changes to the database
        await _context.SaveChangesAsync();
        // Return the newly created user
        return user;
    }

    // Read one User by their Identity ID
    public async Task<User?> ReadAsync (string id)
    {
        // Load the user and their related financial records
        return await _context.Users
            .Include(u => u.Incomes)
            .Include(u => u.Expenses)
            .Include(u => u.Budgets)
            .Include(u => u.SavingsGoals)
            .Include(u => u.Categories)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    // Read all Users
    public async Task<IEnumerable<User>> ReadAllAsync()
    {
        // Use Include to load related User and Category entities for all users
        return await _context.Users
        .Include(u => u.Incomes)
        .Include(u => u.Expenses)
        .Include(u => u.Budgets)
        .Include(u => u.SavingsGoals)
        .Include(u => u.Categories)
        .ToListAsync();
    }

    // Update User
    public async Task<User?> UpdateAsync(string oldId, User user)
    {
        // Find the existing user by its ID
        var existing = await _context.Users.FindAsync(oldId);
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
        await _context.SaveChangesAsync();
        return existing;
    }

    // Delete User
    public async Task<bool> DeleteAsync (string Id)
    {
        // Find the existing user by its ID
        var existing = await _context.Users.FindAsync(Id);
        // If the user does not exist, return false
        if (existing is null)
        {
            return false;
        }
        
        // Remove the existing user from the DbSet and save changes
        _context.Users.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}