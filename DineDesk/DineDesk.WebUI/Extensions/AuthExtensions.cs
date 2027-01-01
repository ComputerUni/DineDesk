using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DineDesk.WebUI.Extensions
{
    public static class AuthExtensions
    {
        public static async Task<ClaimsPrincipal> SignInWithJwtAsync(this HttpContext httpContext, string token)
        {
            var jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(token);
            var claims = jwtToken.Claims.ToList();
            claims.Add(new Claim("AccessToken", token));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties { ExpiresUtc = jwtToken.ValidTo });
            return principal;
        }
    }
}
