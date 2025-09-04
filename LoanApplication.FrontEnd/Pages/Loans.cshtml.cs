using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LoanApplication.FrontEnd.Models;
using System.Text.Json;

namespace LoanApplication.FrontEnd.Pages
{
    public class LoansModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public List<Loan> UserLoans { get; set; } = new List<Loan>();
        
        [TempData] // Used for passing messages between pages
        public string ErrorMessage { get; set; }

        public LoansModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> OnGetAsync(int userId)
        {
            if (userId <= 0)
            {
                ErrorMessage = "Invalid User ID.";
                return RedirectToPage("./Index");
            }
            
            var httpClient = _httpClientFactory.CreateClient("LoanApiClient");
            var response = await httpClient.GetAsync($"/api/users/{userId}/loans");

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var loans = JsonSerializer.Deserialize<List<Loan>>(responseContent, 
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                UserLoans = loans ?? new List<Loan>();
                return Page();
            }
            else
            {
                // Handle API errors
                ErrorMessage = "Could not retrieve loans. The user may not exist or the API is unavailable.";
                return RedirectToPage("./Index");
            }
        }
    }
}