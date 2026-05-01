using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

public class RegisterModel : PageModel
{
    [BindProperty] public string Username { get; set; }
    [BindProperty] public string Email { get; set; }
    [BindProperty] public string Password { get; set; }

    public async Task<IActionResult> OnPost()
    {
        var client = new HttpClient();

        var user = new
        {
            Username,
            Email,
            Password
        };

        var response = await client.PostAsJsonAsync(
            "https://localhost:5001/api/auth/register", user);

        if (response.IsSuccessStatusCode)
        {
            ViewData["Message"] = "Registered Successfully!";
            return RedirectToPage("Login");
        }

        ViewData["Message"] = "User already exists!";
        return Page();
    }
}