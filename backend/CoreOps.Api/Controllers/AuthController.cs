using System;
using System.Net;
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

            var token = TokenService.GenerateToken(user.Id, user.Email, user.FullName, user.Role);
            return Content(HttpStatusCode.Created, new AuthResponse
            {
                Token = token.Token,
                ExpiresAt = token.ExpiresAtUtc,
                User = user
            });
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

            var token = TokenService.GenerateToken(row.User.Id, row.User.Email, row.User.FullName, row.User.Role);
            return Ok(new AuthResponse
            {
                Token = token.Token,
                ExpiresAt = token.ExpiresAtUtc,
                User = row.User
            });
        }

        [HttpGet, Route("me"), JwtAuth]
        public IHttpActionResult Me()
        {
            var principal = User as ClaimsPrincipal;
            var idClaim = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idClaim, out var userId))
                return Unauthorized();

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
                DbHelper.P("@id", userId));

            if (user == null) return NotFound();
            return Ok(user);
        }
    }
}
