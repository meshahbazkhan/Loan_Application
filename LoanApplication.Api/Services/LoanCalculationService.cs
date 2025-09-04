using LoanApplication.Api.Models;

namespace LoanApplication.Api.Services;

public class LoanCalculationService
{
    public List<LoanTerm> GenerateLoanSchedule(Loan loan)
    {
        var monthlyInterestRate = (double)loan.AnnualInterestRate / 12 / 100;
        var totalMonths = loan.LoanTermInYears * 12;
        var remainingBalance = (double)loan.Amount;
        var schedule = new List<LoanTerm>();

        // Amortization formula
        var monthlyPayment = (remainingBalance * monthlyInterestRate * Math.Pow(1 + monthlyInterestRate, totalMonths)) / (Math.Pow(1 + monthlyInterestRate, totalMonths) - 1);

        for (int month = 1; month <= totalMonths; month++)
        {
            var interestThisMonth = remainingBalance * monthlyInterestRate;
            var principalThisMonth = monthlyPayment - interestThisMonth;
            remainingBalance -= principalThisMonth;

            // Ensure the final payment pays off the loan exactly.
            if (month == totalMonths)
            {
                remainingBalance = 0;
            }

            schedule.Add(new LoanTerm
            {
                Month = month,
                MonthlyPayment = Math.Round((decimal)monthlyPayment, 2),
                RemainingBalance = Math.Round((decimal)remainingBalance, 2)
            });
        }
        return schedule;
    }
}
public class LoanTerm
{
    public int Month { get; set; }
    public decimal RemainingBalance { get; set; }
    public decimal MonthlyPayment { get; set; }
}