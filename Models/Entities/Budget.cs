using System.ComponentModel.DataAnnotations;
namespace PersonalBudgetingAndFinanceApp.Models.Entities;

// class for user budgets
public class Budget
{
    // Primary key
    public int BudgetId {get; set;}

    // Budget name
    [Required]
    [StringLength(100)]
    public string BudgetName {get; set;} = string.Empty;

    // Budget month
    [Required]
    public string Month {get; set;} = string.Empty;

    // Budget year
    [Range(2000, 2100)]
    public int Year {get; set;}

    // Expected income
    [Range(typeof(decimal), "0", "999999999.99")]
    public decimal ExpectedIncome {get; set;}

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // ---------- One-to-many ----------

    // User -> Budget
    // Foreign key to ASP.NET Core Identity User
    public string UserId {get; set;} = string.Empty;

    // Navigation property
    public User? User {get; set;}

    // [one-to-many] Budget -> BudgetCategory // one budget can have many budget categories
    // [many-to-many] Budget <--> Category // needs BudgetCategory as join entity // a Budget can have multiple Categories
    public ICollection<BudgetCategory> BudgetCategories {get; set;} = [];
}