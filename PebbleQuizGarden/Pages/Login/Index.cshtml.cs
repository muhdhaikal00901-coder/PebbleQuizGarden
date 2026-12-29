using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace PebbleQuizGarden.Pages.Login
{
    [EnableRateLimiting("Login")]
    public class IndexModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public IndexModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [BindProperty, Required]
        public string Username { get; set; } = string.Empty;

        [BindProperty, Required]
        public string Password { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string ReturnUrl { get; set; }

        public string ErrorMessage { get; set; }

        /// <summary>There is no password in the beginning, so nobody can sign in with a known one</summary>
        public bool PasswordIsSet => !string.IsNullOrWhiteSpace(_configuration["Admin:Password"]);

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove(nameof(ReturnUrl));
            if (!PasswordIsSet || !ModelState.IsValid)
            {
                return Page();
            }

            var isValid = Same(Username.Trim(), _configuration["Admin:Username"]) & Same(Password, _configuration["Admin:Password"]);
            if (!isValid)
            {
                ErrorMessage = "Invalid username or password. Please try again.";
                return Page();
            }

            var claims = new List<Claim> { new Claim(ClaimTypes.Name, Username.Trim()) };
            await HttpContext.SignInAsync("MyCookieAuth", new ClaimsPrincipal(new ClaimsIdentity(claims, "MyCookieAuth")));

            if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
            {
                return Redirect(ReturnUrl);
            }

            return RedirectToPage("/Question/Index");
        }

        // Takes the same time for every wrong password, so the time gives no hint
        private static bool Same(string given, string expected)
        {
            return CryptographicOperations.FixedTimeEquals(
                SHA256.HashData(Encoding.UTF8.GetBytes(given ?? string.Empty)),
                SHA256.HashData(Encoding.UTF8.GetBytes(expected ?? string.Empty)));
        }
    }
}
