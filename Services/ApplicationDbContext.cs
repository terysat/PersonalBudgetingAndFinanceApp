using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PersonalBudgetingAndFinanceApp.Models.Entities;

namespace PersonalBudgetingAndFinanceApp.Services;

// IdentityDbContext includes DbContext functionality
// PLUS the tables needed for ASP.NET Core Identity
public class ApplicationDbContext : IdentityDbContext<User>
{
    public  ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    // Entities
    public DbSet<Income> Incomes => Set<Income>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Budget> Budgets => Set<Budget>();
    public DbSet<BudgetCategory> BudgetCategories => Set<BudgetCategory>();
    public DbSet<SavingsGoal> SavingsGoals => Set<SavingsGoal>();
    public DbSet<SavingsContribution> SavingsContributions => Set<SavingsContribution>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Store contribution descriptions in a non-nullable database column.
        modelBuilder.Entity<SavingsContribution>()
            .Property(sc => sc.ContributionDescription)
            .IsRequired();

        // Prevent users from creating duplicate budgets for the same month and year
        modelBuilder.Entity<Budget>()
            .HasIndex(b => new { b.UserId, b.Month, b.Year })
            .IsUnique();

        // composite primary key for BudgetCategory (bc)
        // A BudgetCategory is uniquely identified by BOTH IDs
        modelBuilder.Entity<BudgetCategory>()
            .HasKey(bc => new {bc.BudgetId, bc.CategoryId});

        // One Budget can have many BudgetCategories
        modelBuilder.Entity<BudgetCategory>()
            .HasOne(bc => bc.Budget)
            .WithMany(b => b.BudgetCategories)
            .HasForeignKey(bc => bc.BudgetId);

        // One Category can belong to many BudgetCategories
        modelBuilder.Entity<BudgetCategory>()
            .HasOne(bc => bc.Category)
            .WithMany(c => c.BudgetCategories)
            .HasForeignKey(bc => bc.CategoryId);
    }


    // One-to-one relationships
    // IF WE NEED ONE WE CAN ADD User -> UserProfile
    // would have to create anotehr entity, Irepository, repository

    // One-to-many relationships
    // User -> Income
    // User -> Expense
    // User -> Budget
    // User -> SavingsGoal
    // User -> Category
    // SavingsGoal -> SavingsContribution
    // Category -> Expense
    // Category -> BudgetCategory
    // Budget -> BudgetCategory
    // *if we need*: user -> notification

    // Many-to-many realtionships
    // Budget <--> Category // needs BudgetCategory as join entity
}