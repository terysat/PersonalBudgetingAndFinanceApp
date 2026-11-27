using System.ComponentModel.DataAnnotations;
namespace PersonalBudgetingAndFinanceApp.Models.Entities;

// class that connects budget and expense categories for budgets
public class BudgetCategory
{
    // // Primary key
    // public int BudgetCategoryId {get; set;}

    // // Category name
    // public string BudgetCategoryName {get; set;} = string.Empty;

    // Budget category spending limit
    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal BudgetAmount {get; set;}

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // Budget <--> Category // needs BudgetCategory as join entity

    // Category -> BudgetCategory
    // Foreign key to Category
    public int CategoryId {get; set;}
    // Navigation property
    public Category? Category {get; set;}

    // Budget -> BudgetCategory
    // Foreign key to Budget
    public int BudgetId {get; set;}
    // Navigation property
    public Budget? Budget {get; set;}

    
    

}

// ********** NEED TO FINISH!!!! **************