using System.ComponentModel.DataAnnotations;

namespace PersonalBudgetingAndFinanceApp.Models.Entities;

// Class for user expenses
public class Expense : IValidatableObject
{
    // Primary key
    public int ExpenseId {get; set;}

    // Expense amount
    [Range(typeof(decimal), "0.01", "999999999999.99")]
    public decimal ExpenseAmount { get; set; }

    // // Expense category
    // public string ExpenseCategory {get; set;} = string.Empty;

    // Date recieved
    public DateOnly ExpenseDate {get; set;}
    
    // Optional description
    [StringLength(500)]
    public string? ExpenseDescription { get; set; }

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // ---------- One-to-many ----------

    // User -> Expense
    // Foreign key to ASP.NET Core Identity User
    public string UserId {get; set;} = string.Empty;
    // Navigation property
    public User? User {get; set;}

    // Category -> Expense
    // Foreign key to Category
    [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
    public int CategoryId { get; set; }
    // Navigation property
    public Category? Category {get; set;}

    /* ----------------------------------
                VALIDATION
    ------------------------------------- */

    // Validate the expense information
    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        // Ensure a valid expense date was provided
        if (ExpenseDate == default)
        {
            yield return new ValidationResult(
                "Please enter a valid expense date.",
                new[] { nameof(ExpenseDate) });
        }
    }

}