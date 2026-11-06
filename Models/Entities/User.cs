using System.ComponentModel.DataAnnotations;
namespace PersonalBudgetingAndFinanceApp.Models.Entities;

public class User
{
    // primary key
    public int UserId {get; set;}

    // first name
    [StringLength (128)]
    public string FirstName {get; set;} = string.Empty;

    // middle name, can be null
    [StringLength (128)]
    public string? MiddleName {get; set;}

    // last name
    [StringLength (128)]
    public string LastName {get; set;} = string.Empty;

    // email
    [StringLength (128)]
    public string Email {get; set;} = string.Empty;

    // password **GONNA NEED TO FIX THIS ONE***
    public string Password {get; set;} = string.Empty;
}