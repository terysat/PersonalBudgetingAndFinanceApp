using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Interface for User Repository
public interface IUserRepository
{
    // Create User
    Task<User> CreateAsync(User user);

    // Read One User
    Task<User?> ReadAsync(string Id);

    // Read All Users
    Task<IEnumerable<User>> ReadAllAsync();

    // Update User
    Task<User?> UpdateAsync(string OldId, User user);

    // Delete User
    Task<bool> DeleteAsync(string Id);
}