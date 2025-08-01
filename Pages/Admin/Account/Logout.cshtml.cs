
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authentication.Cookies;
using Code.Clean.net.RazorPages.Components.Contracts;

namespace Code.Clean.net.RazorPages.Pages.Admin.Account
{
    public class LogoutModel : PageModel
    {
        private readonly IAuthService _authService;

        public LogoutModel(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<IActionResult> OnGet()
        {
            _authService.ApiLogout();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);          
            return Redirect("/admin/account/login");
        }
    }
}
