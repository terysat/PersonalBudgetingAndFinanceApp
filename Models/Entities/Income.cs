using System.ComponentModel.DataAnnotations;

namespace PersonalBudgetingAndFinanceApp.Models.Entities;

// class for user income
public class Income
{
    // Primary key
    public int IncomeId {get; set;}

    // Income amount
    [Range(typeof(decimal), "0.01", "999999999999.99")]
    public decimal IncomeAmount {get; set;}

    // Income source
    [Required]
    [StringLength(100)]
    public string IncomeSource {get; set;} = string.Empty;

    // Date recieved
    public DateOnly IncomeDate {get; set;}
    
    // Optional description
    public string? IncomeDescription {get; set;}

    /* ----------------------------------
                Relationships
    ------------------------------------- */

    // ---------- One-to-many ----------

    // User -> Income
    // Foreign key to ASP.NET Core Identity User
    public string UserId {get; set;} = string.Empty;
    // Navigation property
    public User? User {get; set;}
}