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
    }
}
