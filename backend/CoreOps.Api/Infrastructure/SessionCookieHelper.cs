using System;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;

namespace CoreOps.Api.Infrastructure
{
    public static class SessionCookieHelper
    {
        public static string CookieName =>
            ConfigurationManager.AppSettings["SessionCookieName"] ?? "webosphere_session";

        public static string ExtractToken(HttpRequestMessage request, out string source)
        {
            source = null;

            var authHeader = request.Headers.Authorization;
            if (authHeader != null
                && string.Equals(authHeader.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase)
                && !string.IsNullOrWhiteSpace(authHeader.Parameter))
            {
                source = "Bearer";
                return authHeader.Parameter.Trim();
            }

            var cookies = request.Headers.GetCookies(CookieName);
            var cookieHeader = cookies.FirstOrDefault();
            var cookieState = cookieHeader?[CookieName];
            if (cookieState != null && !string.IsNullOrWhiteSpace(cookieState.Value))
            {
                source = "Cookie";
                return cookieState.Value.Trim();
            }

            return null;
        }

        public static void AppendSessionCookie(HttpResponseMessage response, string token, DateTime expiresAtUtc)
        {
            var maxAge = expiresAtUtc - DateTime.UtcNow;
            if (maxAge < TimeSpan.Zero) maxAge = TimeSpan.Zero;

            var cookie = new CookieHeaderValue(CookieName, token)
            {
                HttpOnly = true,
                Path = "/",
                Expires = new DateTimeOffset(DateTime.SpecifyKind(expiresAtUtc, DateTimeKind.Utc)),
                MaxAge = maxAge
            };

            if (HttpContext.Current != null && HttpContext.Current.Request.IsSecureConnection)
            {
                cookie.Secure = true;
            }

            response.Headers.AddCookies(new[] { cookie });
        }

        public static void ClearSessionCookie(HttpResponseMessage response)
        {
            var cookie = new CookieHeaderValue(CookieName, string.Empty)
            {
                HttpOnly = true,
                Path = "/",
                Expires = DateTimeOffset.UtcNow.AddDays(-1),
                MaxAge = TimeSpan.Zero
            };

            response.Headers.AddCookies(new[] { cookie });
        }

        public static string GetClientIp(HttpRequestMessage request)
        {
            if (request.Headers.Contains("X-Forwarded-For"))
            {
                var forwarded = request.Headers.GetValues("X-Forwarded-For").FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(forwarded))
                    return forwarded.Split(',')[0].Trim();
            }

            if (HttpContext.Current != null)
                return HttpContext.Current.Request.UserHostAddress;

            return null;
        }

        public static string GetUserAgent(HttpRequestMessage request)
        {
            var ua = request.Headers.UserAgent?.ToString();
            if (string.IsNullOrWhiteSpace(ua)) return null;
            return ua.Length > 300 ? ua.Substring(0, 300) : ua;
        }
    }
}
