
using Code.Clean.net.RazorPages.Utility;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Code.Clean.net.RazorPages.Pages.Admin.Management
{
    [CheckPermission(1)]
    public class DashboardModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
