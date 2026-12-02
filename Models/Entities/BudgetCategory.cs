using System.ComponentModel.DataAnnotations;
namespace PersonalBudgetingAndFinanceApp.Models.Entities;

// class that connects budget and expense categories for budgets
public class BudgetCategory
{
    // Budget category spending limit (a user can set a $0 spending limit on a category)
    [Range(typeof(decimal), "0", "999999999.99",
        ErrorMessage = "Budget amount cannot be negative.")]
    public decimal BudgetAmount {get; set;}

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // Budget <--> Category // needs BudgetCategory as join entity

    // Category -> BudgetCategory
    // Foreign key to Category
    [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
    public int CategoryId {get; set;}
    // Navigation property
    public Category? Category {get; set;}

    // Budget -> BudgetCategory
    // Foreign key to Budget
    [Range(1, int.MaxValue, ErrorMessage = "Please select a budget.")]
    public int BudgetId {get; set;}
    // Navigation property
    public Budget? Budget {get; set;}
}