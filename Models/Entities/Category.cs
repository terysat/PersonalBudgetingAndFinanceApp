using System.ComponentModel.DataAnnotations;

namespace PersonalBudgetingAndFinanceApp.Models.Entities;

// class for expense and budget categories
public class Category
{
    // Primary key
    public int CategoryId {get; set;}

    // Category name
    [Required(ErrorMessage = "Please enter a category name.")]
    [StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    // Optional description
    [StringLength(500)]
    public string? CategoryDescription { get; set; }

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // ---------- One-to-many ----------

    // User -> Category
    // Foreign key to ASP.NET Core Identity User
    public string UserId {get; set;} = string.Empty;
    // Navigation property
    public User? User {get; set;}

    // Category -> Expense // Categories can be used for many expenses
    public ICollection<Expense> Expenses {get; set;} = [];
    
    // [one-to-many] Category -> BudgetCategories // Categories can be used for many budget categories
    // [many-to-many] Budget <--> Category // needs BudgetCategory as join entity // a Budget can have multiple Categories
    public ICollection<BudgetCategory> BudgetCategories {get; set;} = [];
}