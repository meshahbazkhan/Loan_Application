using System.ComponentModel.DataAnnotations;

namespace LoanApplication.FrontEnd.Models
{
    public class LoanFormModel
    {
        [Required(ErrorMessage = "User ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "User ID must be a positive number.")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Amount is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Annual Interest Rate is required.")]
        [Range(0.01, 100.00, ErrorMessage = "Interest rate must be between 0.01% and 100%.")]
        public decimal AnnualInterestRate { get; set; }

        [Required(ErrorMessage = "Loan Term is required.")]
        [Range(1, 50, ErrorMessage = "Loan term must be between 1 and 50 years.")]
        public int LoanTerm { get; set; }

        [Required(ErrorMessage = "Payment Frequency is required.")]
        public string PaymentFrequency { get; set; }
    }
}