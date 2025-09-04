using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace LoanApplication.FrontEnd.Pages
{
    public class AddUserModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AddUserModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty]
        public string UserName { get; set; }

        [TempData]
        public string Message { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(UserName))
            {
                Message = "User name cannot be empty.";
                return Page();
            }

            var httpClient = _httpClientFactory.CreateClient("UserApiClient");
            var content = new StringContent($"\"{UserName}\"", Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync("/apply", content);

            if (response.IsSuccessStatusCode)
            {
                Message = $"User '{UserName}' added successfully!";
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                Message = $"Error adding user: {error}";
            }

            return Page();
        }
    }
}