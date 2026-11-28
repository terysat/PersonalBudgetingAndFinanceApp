using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// Interface for User Repository
public interface IUserRepository
{
    // ASPNETCORE Identity User handles Create and delete User

    // Read One User
    Task<User?> ReadAsync(string id);

    // Read All Users
    // Intended for authorized administrative use
    Task<IEnumerable<User>> ReadAllAsync();

    // Update User Profile
    Task<User?> UpdateAsync(string id, User user);
}