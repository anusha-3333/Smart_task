using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

public class LoginModel : PageModel
{
    [BindProperty] public string Email { get; set; }
    [BindProperty] public string Password { get; set; }

    public async Task<IActionResult> OnPost()
    {
        var client = new HttpClient();

        var user = new
        {
            Email,
            Password
        };

        var response = await client.PostAsJsonAsync(
            "https://localhost:5001/api/auth/login", user);

        if (response.IsSuccessStatusCode)
        {
            return RedirectToPage("/Dashboard");
        }

        ViewData["Error"] = "Invalid login!";
        return Page();
    }
}