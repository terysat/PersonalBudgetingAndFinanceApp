namespace PersonalBudgetingAndFinanceApp.Models.Entities;

public class Expense
{
    // primary key
    public int ExpenseId {get; set;}

    // expense amount
    public decimal ExpenseAmount {get; set;}

    // expense category
    public string ExpenseCategory {get; set;} = string.Empty;

    // date recieved
    public DateOnly ExpenseDate {get; set;}
    
    // optional description
    public string? ExpenseDescription {get; set;}
}