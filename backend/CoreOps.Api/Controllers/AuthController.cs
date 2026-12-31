using System;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;
using CoreOps.Api.Infrastructure;
using CoreOps.Api.Models;

namespace CoreOps.Api.Controllers
{
    [RoutePrefix("api/auth")]
    public class AuthController : ApiController
    {
        [HttpPost, Route("register"), AllowAnonymous]
        public IHttpActionResult Register(RegisterRequest req)
        {
            if (req == null || !ModelState.IsValid)
                return BadRequest(ModelState);

            var email = req.Email.Trim().ToLowerInvariant();
            var exists = Convert.ToInt32(DbHelper.ExecuteScalar(
                "SELECT COUNT(1) FROM users WHERE LOWER(email) = @email",
                DbHelper.P("@email", email)));

            if (exists > 0)
                return Content(HttpStatusCode.Conflict, new { message = "An account with this email already exists." });

            var hash = PasswordHasher.Hash(req.Password);
            var id = DbHelper.ExecuteInsert(
                @"INSERT INTO users (full_name, email, password_hash, role, phone, status)
                  VALUES (@fullName, @email, @passwordHash, 'Staff', @phone, 'Active')",
                DbHelper.P("@fullName", req.FullName.Trim()),
                DbHelper.P("@email", email),
                DbHelper.P("@passwordHash", hash),
                DbHelper.P("@phone", string.IsNullOrWhiteSpace(req.Phone) ? null : req.Phone.Trim()));

            var user = new UserDto
            {
                Id = id,
                FullName = req.FullName.Trim(),
                Email = email,
                Role = "Staff",
                Phone = string.IsNullOrWhiteSpace(req.Phone) ? null : req.Phone.Trim(),
                Status = "Active",
                CreatedAt = DateTime.UtcNow
            };

            return ResponseMessage(CreateSessionResponse(HttpStatusCode.Created, user));
        }

        [HttpPost, Route("login"), AllowAnonymous]
        public IHttpActionResult Login(LoginRequest req)
        {
            if (req == null || !ModelState.IsValid)
                return BadRequest(ModelState);

            var email = req.Email.Trim().ToLowerInvariant();
            var row = DbHelper.QuerySingle(
                @"SELECT TOP 1 id, full_name, email, password_hash, role, phone, status, created_at
                  FROM users WHERE LOWER(email) = @email",
                r => new
                {
                    User = new UserDto
                    {
                        Id = DbHelper.GetInt(r, "id"),
                        FullName = DbHelper.GetString(r, "full_name"),
                        Email = DbHelper.GetString(r, "email"),
                        Role = DbHelper.GetString(r, "role"),
                        Phone = DbHelper.GetString(r, "phone"),
                        Status = DbHelper.GetString(r, "status"),
                        CreatedAt = DbHelper.GetDateTime(r, "created_at")
                    },
                    PasswordHash = DbHelper.GetString(r, "password_hash")
                },
                DbHelper.P("@email", email));

            if (row == null || !PasswordHasher.Verify(req.Password, row.PasswordHash))
                return Content(HttpStatusCode.Unauthorized, new { message = "Invalid email or password." });

            if (!string.Equals(row.User.Status, "Active", StringComparison.OrdinalIgnoreCase))
                return Content(HttpStatusCode.Forbidden, new { message = "Your account is inactive. Contact an administrator." });

            return ResponseMessage(CreateSessionResponse(HttpStatusCode.OK, row.User));
        }

        [HttpPost, Route("logout"), JwtAuth]
        public IHttpActionResult Logout()
        {
            var principal = User as ClaimsPrincipal;
            var jti = principal?.FindFirst("jti")?.Value;
            if (!string.IsNullOrWhiteSpace(jti))
            {
                DbHelper.ExecuteNonQuery(
                    @"UPDATE dbo.user_sessions
                      SET is_active = 0, revoked_at = SYSUTCDATETIME()
                      WHERE jti = @jti",
                    DbHelper.P("@jti", jti));
            }

            var response = Request.CreateResponse(HttpStatusCode.OK, ApiMessage.Ok("Logged out successfully."));
            SessionCookieHelper.ClearSessionCookie(response);
            return ResponseMessage(response);
        }

        [HttpPost, Route("logout-all"), JwtAuth]
        public IHttpActionResult LogoutAll()
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue) return Unauthorized();

            var count = DbHelper.ExecuteNonQuery(
                @"UPDATE dbo.user_sessions
                  SET is_active = 0, revoked_at = SYSUTCDATETIME()
                  WHERE user_id = @userId AND is_active = 1",
                DbHelper.P("@userId", userId.Value));

            var response = Request.CreateResponse(HttpStatusCode.OK, new { message = $"Revoked {count} active session(s).", revokedCount = count });
            SessionCookieHelper.ClearSessionCookie(response);
            return ResponseMessage(response);
        }

        [HttpGet, Route("sessions"), JwtAuth]
        public IHttpActionResult Sessions()
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue) return Unauthorized();

            var currentJti = (User as ClaimsPrincipal)?.FindFirst("jti")?.Value;
            var items = DbHelper.Query(
                @"SELECT TOP 20 id, jti, auth_method, ip_address, user_agent, issued_at, expires_at, revoked_at, is_active
                  FROM dbo.user_sessions
                  WHERE user_id = @userId
                  ORDER BY issued_at DESC",
                r =>
                {
                    var jti = DbHelper.GetString(r, "jti");
                    var revokedOrdinal = r.GetOrdinal("revoked_at");
                    return new SessionDto
                    {
                        Id = DbHelper.GetInt(r, "id"),
                        Jti = jti,
                        AuthMethod = DbHelper.GetString(r, "auth_method"),
                        IpAddress = DbHelper.GetString(r, "ip_address"),
                        UserAgent = DbHelper.GetString(r, "user_agent"),
                        IssuedAt = DbHelper.GetDateTime(r, "issued_at"),
                        ExpiresAt = DbHelper.GetDateTime(r, "expires_at"),
                        RevokedAt = r.IsDBNull(revokedOrdinal) ? (DateTime?)null : Convert.ToDateTime(r.GetValue(revokedOrdinal)),
                        IsActive = Convert.ToBoolean(r.GetValue(r.GetOrdinal("is_active"))),
                        IsCurrent = !string.IsNullOrWhiteSpace(currentJti) && string.Equals(jti, currentJti, StringComparison.Ordinal)
                    };
                },
                DbHelper.P("@userId", userId.Value));

            return Ok(items);
        }

        [HttpGet, Route("me"), JwtAuth]
        public IHttpActionResult Me()
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue) return Unauthorized();

            var user = DbHelper.QuerySingle(
                "SELECT id, full_name, email, role, phone, status, created_at FROM users WHERE id = @id",
                r => new UserDto
                {
                    Id = DbHelper.GetInt(r, "id"),
                    FullName = DbHelper.GetString(r, "full_name"),
                    Email = DbHelper.GetString(r, "email"),
                    Role = DbHelper.GetString(r, "role"),
                    Phone = DbHelper.GetString(r, "phone"),
                    Status = DbHelper.GetString(r, "status"),
                    CreatedAt = DbHelper.GetDateTime(r, "created_at")
                },
                DbHelper.P("@id", userId.Value));

            if (user == null) return NotFound();
            return Ok(user);
        }

        private HttpResponseMessage CreateSessionResponse(HttpStatusCode statusCode, UserDto user)
        {
            var issued = TokenService.GenerateToken(user.Id, user.Email, user.FullName, user.Role);

            DbHelper.ExecuteNonQuery(
                @"INSERT INTO dbo.user_sessions (jti, user_id, auth_method, ip_address, user_agent, issued_at, expires_at, is_active)
                  VALUES (@jti, @userId, 'Bearer+Cookie', @ip, @ua, SYSUTCDATETIME(), @expiresAt, 1)",
                DbHelper.P("@jti", issued.Jti),
                DbHelper.P("@userId", user.Id),
                DbHelper.P("@ip", SessionCookieHelper.GetClientIp(Request)),
                DbHelper.P("@ua", SessionCookieHelper.GetUserAgent(Request)),
                DbHelper.P("@expiresAt", issued.ExpiresAtUtc));

            var body = new AuthResponse
            {
                Token = issued.Token,
                ExpiresAt = issued.ExpiresAtUtc,
                User = user
            };

            var response = Request.CreateResponse(statusCode, body);
            SessionCookieHelper.AppendSessionCookie(response, issued.Token, issued.ExpiresAtUtc);
            return response;
        }

        private int? GetCurrentUserId()
        {
            var principal = User as ClaimsPrincipal;
            var idClaim = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(idClaim, out var userId) ? userId : (int?)null;
        }
    }
}
