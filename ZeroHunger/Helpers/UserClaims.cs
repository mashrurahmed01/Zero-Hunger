using System.Security.Claims;

namespace ZeroHunger.Helpers
{
    public static class UserClaims
    {
        public static int GetUserId(this ClaimsPrincipal user)
        {
            var value = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(value) || !int.TryParse(value, out var id))
                throw new Exception("User id claim is missing");
            return id;
        }

        public static string GetRole(this ClaimsPrincipal user)
        {
            return user.FindFirstValue(ClaimTypes.Role)
                ?? throw new Exception("Role claim is missing");
        }
    }
}
