using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LoanApplication.FrontEnd.Models;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace LoanApplication.FrontEnd.Pages;

public class LoanScheduleModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    [BindProperty(SupportsGet = true)]
    public int LoanId { get; set; }

    public List<LoanSchedule> loanSchedule { get; set; } = new List<LoanSchedule>();

    public LoanScheduleModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }
    public class LoanSchedule
    {
        public int month { get; set; }
        public decimal monthlyPayment { get; set; }
        public decimal remainingBalance { get; set; }
    }

    public async Task OnGetAsync()
    {
        if (LoanId > 0)
        {
            var httpClient = _httpClientFactory.CreateClient("LoanApiClient");
            try
            {
                // Make a GET request to the API to get loans for the specific user
                var response = await httpClient.GetAsync($"/Loans/{LoanId}/GetLoanSchedule");


                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    loanSchedule = JsonSerializer.Deserialize<List<LoanSchedule>>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<LoanSchedule>();
                }
                else
                {
                    // Handle API error, e.g., set an error message
                    // Message = "Failed to load loans.";
                }
            }
            catch (Exception ex)
            {
                // Handle network or serialization errors
                // Message = $"An error occurred: {ex.Message}";
            }
        }
    }

}

