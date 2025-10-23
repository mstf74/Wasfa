using Microsoft.AspNetCore.StaticFiles;
using System.Security.Claims;

namespace Wasfa.Helpers
{
    public static class UserClaims
    {
        public static int GetUserId(ClaimsPrincipal user)
        {
            var claim = user.FindFirst(ClaimTypes.NameIdentifier).Value;
            int.TryParse(claim, out int userId);
            return userId;
        }
        public static string GetStripecustomerId(ClaimsPrincipal user)
        {
            var claim = user.FindFirst("StripeCostumerId")?.Value;
            return claim;
        }
        public static string GetUserEmail(ClaimsPrincipal user)
        {
            var claim = user.FindFirst(ClaimTypes.Email)?.Value;
            return claim;
        }
        public static string GetUserName(ClaimsPrincipal user)
        {
            var claim = user.FindFirst(ClaimTypes.Name)?.Value;
            return claim;
        }
    }
}
