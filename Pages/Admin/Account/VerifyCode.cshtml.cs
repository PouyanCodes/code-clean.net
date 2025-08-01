
using System.Text;
using System.Text.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MaWeb.Application.Contracts.Infrastructure;
using Microsoft.AspNetCore.Authentication.Cookies;
using Code.Clean.net.RazorPages.Components.Contracts;
using Code.Clean.net.RazorPages.Models.ModelViews.Account;

namespace Code.Clean.net.RazorPages.Pages.Admin.Account
{
    public class VerifyCodeModel : PageModel
    {
        private readonly IAuthService _authService;
        private readonly ITotpProvider _totpService;

        public VerifyCodeModel(IAuthService authService, ITotpProvider totpService)
        {
            _authService = authService;
            _totpService = totpService;
        }

        [BindProperty]
        public VerifyCodeVM Login { get; set; }


        public IActionResult OnGet(string phoneNumber)
        {
            if (User.Identity.IsAuthenticated)
                return Redirect("/admin/management/dashboard");

            var PtcTemp = "PTC" + phoneNumber;

            if (!TempData.ContainsKey(PtcTemp))
                return NotFound();

            #region Check Expiration Time

            var totpTempDataModel = JsonSerializer.Deserialize
                <PhoneTotpTemplateDataModel>(TempData[PtcTemp].ToString()!);

            if (totpTempDataModel.ExpirationTime <= DateTime.UtcNow)
            {
                TempData["ErrorMessage"] = "زمان ارسال منقضی شده است";
                TempData["BackToLogin"] = true;
                return Page();
            }

            #endregion

            TempData.Keep(PtcTemp);
            TempData["PhoneNumber"] = phoneNumber;

            return Page();
        }


        public async Task<IActionResult> OnPost()
        {
            var PtcTemp = "PTC" + Login.PhoneNumber;

            if (!TempData.ContainsKey(PtcTemp))
                return NotFound();

            var totpTempDataModel = JsonSerializer.Deserialize
                <PhoneTotpTemplateDataModel>(TempData[PtcTemp].ToString()!);

            var result = _totpService.VerifyTotp(Login.Code, totpTempDataModel.TotpCode);

            if (!result)
            {
                TempData.Keep(PtcTemp);
                TempData["ErrorMessage"] = "کد شما اشتباه است";
                return RedirectToPage("VerifyCode", new { Login.PhoneNumber });
            }

            var user = await _authService.GetUserByPhoneNumber(Login.PhoneNumber);

            if (user == null)
                return NotFound();
            else
            {
                #region Authentication

                var role = await _authService.GetRoleByUserId(user.Id);

                #region Api Login

                var token = _authService.GenerateJwtToken(user.Id, user.Title, role.ToString());
                _authService.ApiLogin(token);

                #endregion

                var claims = new List<Claim>()
                    {
                        new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                        new Claim(ClaimTypes.Name,user.Title),
                        new Claim(ClaimTypes.Role,role.ToString())
                    };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                var properties = new AuthenticationProperties
                {
                    IsPersistent = true
                };

                await HttpContext.SignInAsync(principal, properties);


                #endregion

                return Redirect("/admin/management/dashboard");
            }
        }
    }
}
