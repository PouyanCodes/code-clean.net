
using System.Security.Claims;
using System.Security.Principal;

namespace Code.Clean.net.RazorPages.Utility
{
    public static class IdentityExtensions
    {
        public static int GetUserId(this IIdentity identity)
        {
            ClaimsIdentity claimsIdentity = identity as ClaimsIdentity;
            Claim claim = claimsIdentity?.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null)
                return 0;
            else
                return int.Parse(claim.Value);
        }

        public static int GetRoleId(this IIdentity identity)
        {
            ClaimsIdentity claimsIdentity = identity as ClaimsIdentity;
            Claim claim = claimsIdentity?.FindFirst(ClaimTypes.Role);

            if (claim == null)
                return 0;
            else
                return int.Parse(claim.Value);
        }
    }
}
