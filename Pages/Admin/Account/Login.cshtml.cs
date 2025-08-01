
using System.Text;
using System.Text.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using MaWeb.Application.Tools.Generators;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MaWeb.Application.Contracts.Infrastructure;
using Code.Clean.net.RazorPages.Components.Contracts;
using Code.Clean.net.RazorPages.Models.ModelViews.Account;

namespace Code.Clean.net.RazorPages.Pages.Admin.Account
{
    public class LoginModel : PageModel
    {
        private readonly IAuthService _authService;
        private readonly ITotpProvider _totpService;

        public LoginModel(IAuthService authService, ITotpProvider totpService)
        {
            _authService = authService;
            _totpService = totpService;
        }

        [BindProperty]
        public AdminLoginVM Login { get; set; }


        public IActionResult OnGet()
        {
            if (User.Identity.IsAuthenticated)
                return Redirect("/admin/management/dashboard");
            else
                return Page();
        }


        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            if (!await _authService.UserExistsByPhoneNumber(Login.PhoneNumber))
            {
                ModelState.AddModelError("Login.PhoneNumber", "این شماره در سایت موجود نیست");
                return Page();
            }

            var PtcTemp = "PTC" + Login.PhoneNumber;

            if (TempData.ContainsKey(PtcTemp))
            {
                var totpTempDataModel = JsonSerializer.Deserialize
                    <PhoneTotpTemplateDataModel>(TempData[PtcTemp].ToString()!);

                #region Check Expiration Time

                if (totpTempDataModel != null && totpTempDataModel.ExpirationTime >= DateTime.UtcNow)
                {
                    var expireTime = (totpTempDataModel.ExpirationTime - DateTime.UtcNow).Seconds;
                    ModelState.AddModelError("Login.PhoneNumber", $"زمان زیادی از ارسال آخرین رمز موقت نگذشته است ؛ لطفا {expireTime} ثانیه صبر کنید");
                    TempData.Keep(PtcTemp);
                    return Page();
                }

                #endregion
            }

            var secretKey = CodeGenerator.GenerateRandomText();
            var totpCode = _totpService.GenerateTotp(secretKey);

            // TODO Send Totp Code Via SMS Or Email

            TempData[PtcTemp] = JsonSerializer.Serialize(new PhoneTotpTemplateDataModel()
            {
                TotpCode = totpCode,
                PhoneNumber = Login.PhoneNumber,
                ExpirationTime = DateTime.UtcNow.AddSeconds(15)
            });

            return RedirectToPage("VerifyCode", new { Login.PhoneNumber });
        }
    }
}
