using System;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace CoreOps.Api.Infrastructure
{
    public class JwtAuthAttribute : AuthorizationFilterAttribute
    {
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            var token = SessionCookieHelper.ExtractToken(actionContext.Request, out var source);
            if (string.IsNullOrWhiteSpace(token))
            {
                Deny(actionContext, "Authentication token or session cookie is missing.");
                return;
            }

            var payload = TokenService.ValidateToken(token);
            if (payload == null)
            {
                Deny(actionContext, "Authentication token is invalid or expired.");
                return;
            }

            // Validate active session in database when a session jti is present
            if (!string.IsNullOrWhiteSpace(payload.Jti))
            {
                var isActive = Convert.ToInt32(DbHelper.ExecuteScalar(
                    @"SELECT COUNT(1) FROM dbo.user_sessions
                      WHERE jti = @jti AND user_id = @userId AND is_active = 1 AND expires_at > SYSUTCDATETIME()",
                    DbHelper.P("@jti", payload.Jti),
                    DbHelper.P("@userId", payload.UserId)));

                if (isActive == 0)
                {
                    Deny(actionContext, "Session has been revoked or expired. Please sign in again.");
                    return;
                }
            }

            var identity = new ClaimsIdentity(source ?? "Bearer");
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, payload.UserId.ToString()));
            identity.AddClaim(new Claim(ClaimTypes.Email, payload.Email ?? ""));
            identity.AddClaim(new Claim(ClaimTypes.Name, payload.FullName ?? ""));
            identity.AddClaim(new Claim(ClaimTypes.Role, payload.Role ?? "Staff"));
            if (!string.IsNullOrWhiteSpace(payload.Jti))
                identity.AddClaim(new Claim("jti", payload.Jti));
            identity.AddClaim(new Claim("auth_source", source ?? "Bearer"));

            var principal = new ClaimsPrincipal(identity);
            Thread.CurrentPrincipal = principal;
            if (HttpContext.Current != null)
                HttpContext.Current.User = principal;

            actionContext.RequestContext.Principal = principal;
        }

        private static void Deny(HttpActionContext actionContext, string message)
        {
            actionContext.Response = actionContext.Request.CreateResponse(
                HttpStatusCode.Unauthorized,
                new { message });
        }
    }
}
