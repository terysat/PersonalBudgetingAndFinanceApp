using System.ComponentModel.DataAnnotations;
namespace PersonalBudgetingAndFinanceApp.Models.Entities;

// Class that connects a budget and an expense category.
// This is the join entity for the many-to-many relationship.
public class BudgetCategory
{
    // Budget category spending limit
    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal BudgetAmount {get; set;}

    // Foreign key that identifies the related expense category.
    public int CategoryId { get; set; }

    // Navigation property used to access the related category.
    public Category? Category { get; set; }
    
    // Foreign key that identifies the related budget.
    public int BudgetId { get; set; }

    // Navigation property used to access the related budget.
    public Budget? Budget { get; set; }
}