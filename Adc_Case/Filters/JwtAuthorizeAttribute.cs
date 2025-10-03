using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Adc_Case_Web_UI.Filters
{
    public class JwtAuthorizeAttribute : AuthorizeAttribute
    {
        private readonly string _secretKey = "super_secredfghmnjşdfknjdlfıjkudflıuhnlşıudknjdfjnlıtuukdrglurtduıııııııogluıoterhprtjhogıurhyto45uıt_key_123";

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            try
            {
                // Cookie'den token'ı oku
                var cookie = httpContext.Request.Cookies["AuthToken"];

                if (cookie == null || string.IsNullOrEmpty(cookie.Value))
                {
                    httpContext.Items["AuthError"] = "Cookie bulunamadı!";
                    return false;
                }

                var token = cookie.Value;
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_secretKey);

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = "yourapp",
                    ValidAudience = "yourapp",
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                };

                SecurityToken validatedToken;
                var principal = tokenHandler.ValidateToken(token, validationParameters, out validatedToken);

                // Token'daki tüm claim'leri kontrol et
                var allClaims = string.Join(", ", principal.Claims.Select(c => $"{c.Type}={c.Value}"));
                httpContext.Items["AllClaims"] = allClaims;

                // Role kontrolü
                if (!string.IsNullOrEmpty(Roles))
                {
                    var roles = Roles.Split(',').Select(r => r.Trim()).ToArray();
                    var userRole = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

                    httpContext.Items["RequiredRoles"] = Roles;
                    httpContext.Items["UserRole"] = userRole ?? "ROL YOK!";

                    if (string.IsNullOrEmpty(userRole))
                    {
                        httpContext.Items["AuthError"] = "Token'da rol bilgisi yok!";
                        return false;
                    }

                    if (!roles.Contains(userRole))
                    {
                        httpContext.Items["AuthError"] = $"Rol uyumsuz! Kullanıcı rolü: {userRole}, Gerekli roller: {Roles}";
                        return false;
                    }
                }

                // Identity'yi set et
                httpContext.User = principal;
                return true;
            }
            catch (Exception ex)
            {
                httpContext.Items["AuthError"] = $"Hata: {ex.Message}";
                return false;
            }
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            var authError = filterContext.HttpContext.Items["AuthError"]?.ToString();
            var requiredRoles = filterContext.HttpContext.Items["RequiredRoles"]?.ToString();
            var userRole = filterContext.HttpContext.Items["UserRole"]?.ToString();
            var allClaims = filterContext.HttpContext.Items["AllClaims"]?.ToString();

            filterContext.Controller.TempData["AuthError"] = authError;
            filterContext.Controller.TempData["RequiredRoles"] = requiredRoles;
            filterContext.Controller.TempData["UserRole"] = userRole;
            filterContext.Controller.TempData["AllClaims"] = allClaims;

            // Login'e yönlendir
            filterContext.Result = new RedirectToRouteResult(
                new System.Web.Routing.RouteValueDictionary(
                    new { controller = "User", action = "Login" }
                )
            );
        }
    }
}