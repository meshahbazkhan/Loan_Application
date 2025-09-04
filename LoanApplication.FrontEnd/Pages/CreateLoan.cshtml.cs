using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LoanApplication.FrontEnd.Models;
using System.Text;
using System.Text.Json;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LoanApplication.FrontEnd.Pages
{
    public class CreateLoanModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        [BindProperty]
        public LoanFormModel LoanForm { get; set; }
        public List<User> Users { get; set; } = new List<User>();
        public List<SelectListItem> UserOptions { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? UserName { get; set; }

        [TempData]
        public string Message { get; set; }
        [TempData]
        public bool IsSuccess { get; set; }

        public CreateLoanModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task OnGetAsync()
        {
            var httpClient = _httpClientFactory.CreateClient("LoanApiClient");
            try
            {
                // Make a GET request to the /api/users endpoint
                var response = await httpClient.GetAsync("/GetUsers");

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    Users = JsonSerializer.Deserialize<List<User>>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<User>();
                    // 🌟 Populate the UserOptions property for the dropdown
                    UserOptions = Users.Select(u => new SelectListItem
                    {
                        Value = u.Id.ToString(),
                        Text = u.Name
                    }).ToList();
                }
                else
                {
                    // Handle API error
                    Message = "Failed to load user list. Please try again.";
                    IsSuccess = false;
                }
            }
            catch (Exception ex)
            {
                // Handle network or serialization errors
                Message = $"An error occurred: {ex.Message}";
                IsSuccess = false;
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                IsSuccess = false;
                Message = "Please correct the form errors.";
                return Page();
            }

            var httpClient = _httpClientFactory.CreateClient("LoanApiClient");
            int userIdToUse;

            var paymentFrequencyMap = new Dictionary<string, int>
            {
                { "BiMonthly", 0 },
                { "Monthly", 1 },
                { "SemiAnnually", 2 },
                { "Annually", 3 }
            };
            
            var loanData = new
            {
                UserId = LoanForm.UserId,
                Amount = LoanForm.Amount,
                AnnualInterestRate = LoanForm.AnnualInterestRate,
                LoanTermInYears = LoanForm.LoanTerm,
                PaymentFrequency = paymentFrequencyMap[LoanForm.PaymentFrequency],
            };

            var jsonContent = new StringContent(
                JsonSerializer.Serialize(loanData),
                Encoding.UTF8,
                "application/json"
            );

            var response = await httpClient.PostAsync($"/Loans/{LoanForm.UserId}/apply", jsonContent);

            if (response.IsSuccessStatusCode)
            {
                IsSuccess = true;
                Message = "Loan application submitted successfully!";
                return RedirectToPage("./Loans", new { userId = LoanForm.UserId });
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                IsSuccess = false;
                Message = $"Failed to submit loan application. Server responded with: {response.StatusCode} - {errorContent}";
                return Page();
            }
        }

    }
}