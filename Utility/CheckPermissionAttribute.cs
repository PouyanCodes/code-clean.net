
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Authorization;
using Code.Clean.net.RazorPages.Components.Contracts;

namespace Code.Clean.net.RazorPages.Utility
{
    public class CheckPermissionAttribute : AuthorizeAttribute, IAsyncAuthorizationFilter
    {
        private int _permissionId = 0;
        private IAuthService _authService;

        public CheckPermissionAttribute(int permissionId)
        {
            _permissionId = permissionId;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            _authService = (IAuthService)context.HttpContext.RequestServices.GetService(typeof(IAuthService));

            if (context.HttpContext.User.Identity.IsAuthenticated)
            {
                var userRole = int.Parse(context.HttpContext.User.Identity.GetRoleId().ToString());

                if (!await _authService.CheckPermission(userRole, _permissionId))
                    context.Result = new RedirectResult("/notfound");
            }
            else
            {
                context.Result = new RedirectResult("/admin/account/login");
            }
        }
    }
}
