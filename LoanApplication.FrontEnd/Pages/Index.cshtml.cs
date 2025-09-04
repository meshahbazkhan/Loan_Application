using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LoanApplication.FrontEnd.Models;
using System.Text;
using System.Text.Json;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace LoanApplication.FrontEnd.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    [BindProperty]
    public LoanFormModel LoanForm { get; set; } = new LoanFormModel(); 
    public List<User> Users { get; set; } = new List<User>();
    public List<SelectListItem> UserOptions { get; set; }
    [BindProperty(SupportsGet = true)]
    public string? UserName { get; set; }

    [TempData]
    public string Message { get; set; }
    [TempData]
    public bool IsSuccess { get; set; }

    public IndexModel(IHttpClientFactory httpClientFactory)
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

}