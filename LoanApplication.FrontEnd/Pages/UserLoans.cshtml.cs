using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LoanApplication.FrontEnd.Models;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace LoanApplication.FrontEnd.Pages;

public class UserLoansModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    // Binds the UserId from the query string
    [BindProperty(SupportsGet = true)]
    public int UserId { get; set; }

    // Property to hold the list of loans
    public List<Loan> Loans { get; set; } = new List<Loan>();

    public UserLoansModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }
    
    public class Loan
    {
        public int Id { get; set; }
        public decimal amount { get; set; }
        public decimal annualInterestRate { get; set; }
        public int loanTermInYears { get; set; }
        [JsonPropertyName("paymentFrequency")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PaymentFrequency paymentFrequency { get; set; }
    }
    public enum PaymentFrequency
    {
        BiMonthly = 0,
        Monthly = 1,
        SemiAnnually = 2,
        Annually = 3
    }
    public async Task OnGetAsync()
    {
        if (UserId > 0)
        {
            var httpClient = _httpClientFactory.CreateClient("LoanApiClient");
            try
            {
                // Make a GET request to the API to get loans for the specific user
                var response = await httpClient.GetAsync($"/Loans/{UserId}/GetLoans");


                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    Loans = JsonSerializer.Deserialize<List<Loan>>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<Loan>();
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