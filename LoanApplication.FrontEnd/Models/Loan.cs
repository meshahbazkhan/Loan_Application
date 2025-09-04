namespace LoanApplication.FrontEnd.Models;

// Models/Loan.cs
public class Loan
{
    public int LoanId { get; set; }
    public decimal Amount { get; set; }
    public decimal AnnualInterestRate { get; set; }
    public int LoanTerm { get; set; }
    public string PaymentFrequency { get; set; } // Or a specific enum if you're using one
}