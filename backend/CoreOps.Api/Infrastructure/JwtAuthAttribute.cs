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
            var authHeader = actionContext.Request.Headers.Authorization;
            if (authHeader == null || !string.Equals(authHeader.Scheme, "Bearer", System.StringComparison.OrdinalIgnoreCase))
            {
                Deny(actionContext, "Authentication token is missing.");
                return;
            }

            var payload = TokenService.ValidateToken(authHeader.Parameter);
            if (payload == null)
            {
                Deny(actionContext, "Authentication token is invalid or expired.");
                return;
            }

            var identity = new ClaimsIdentity("Bearer");
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, payload.UserId.ToString()));
            identity.AddClaim(new Claim(ClaimTypes.Email, payload.Email ?? ""));
            identity.AddClaim(new Claim(ClaimTypes.Name, payload.FullName ?? ""));
            identity.AddClaim(new Claim(ClaimTypes.Role, payload.Role ?? "Staff"));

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
