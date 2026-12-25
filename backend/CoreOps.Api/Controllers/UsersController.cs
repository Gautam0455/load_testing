using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Web.Http;
using CoreOps.Api.Infrastructure;
using CoreOps.Api.Models;
using System.Data.SqlClient;

namespace CoreOps.Api.Controllers
{
    [JwtAuth, RoutePrefix("api/users")]
    public class UsersController : ApiController
    {
        private static UserDto Map(IDataRecord r) => new UserDto
        {
            Id = DbHelper.GetInt(r, "id"),
            FullName = DbHelper.GetString(r, "full_name"),
            Email = DbHelper.GetString(r, "email"),
            Role = DbHelper.GetString(r, "role"),
            Phone = DbHelper.GetString(r, "phone"),
            Status = DbHelper.GetString(r, "status"),
            CreatedAt = DbHelper.GetDateTime(r, "created_at")
        };

        [HttpGet, Route("")]
        public IHttpActionResult GetAll(string search = null, string status = null, int page = 1, int pageSize = 10)
        {
            page = Math.Max(1, page);
            pageSize = Math.Min(100, Math.Max(1, pageSize));
            var offset = (page - 1) * pageSize;

            var where = "WHERE 1=1";
            var countParams = new List<SqlParameter>();
            var dataParams = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(search))
            {
                where += " AND (full_name LIKE @search OR email LIKE @search OR role LIKE @search)";
                var pattern = "%" + search.Trim() + "%";
                countParams.Add(DbHelper.P("@search", pattern));
                dataParams.Add(DbHelper.P("@search", pattern));
            }
            if (!string.IsNullOrWhiteSpace(status))
            {
                where += " AND status = @status";
                countParams.Add(DbHelper.P("@status", status.Trim()));
                dataParams.Add(DbHelper.P("@status", status.Trim()));
            }

            var total = Convert.ToInt32(DbHelper.ExecuteScalar($"SELECT COUNT(1) FROM users {where}", countParams.ToArray()));
            dataParams.Add(DbHelper.P("@limit", pageSize));
            dataParams.Add(DbHelper.P("@offset", offset));

            var items = DbHelper.Query(
                $"SELECT id, full_name, email, role, phone, status, created_at FROM users {where} ORDER BY id DESC OFFSET @offset ROWS FETCH NEXT @limit ROWS ONLY",
                Map, dataParams.ToArray());

            var totalAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM users"));
            var activeAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM users WHERE status = 'Active'"));
            var admins = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM users WHERE role = 'Admin'"));

            return Ok(new PagedResult<UserDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                Stats = new Dictionary<string, int>
                {
                    { "total", totalAll },
                    { "active", activeAll },
                    { "highlight", admins }
                }
            });
        }

        [HttpGet, Route("lookup")]
        public IHttpActionResult Lookup()
        {
            var items = DbHelper.Query(
                "SELECT id, full_name, email FROM users ORDER BY full_name",
                r => new LookupItem
                {
                    Id = DbHelper.GetInt(r, "id"),
                    Label = DbHelper.GetString(r, "full_name"),
                    Extra = DbHelper.GetString(r, "email")
                });
            return Ok(items);
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            var item = DbHelper.QuerySingle(
                "SELECT id, full_name, email, role, phone, status, created_at FROM users WHERE id = @id",
                Map, DbHelper.P("@id", id));
            return item == null ? (IHttpActionResult)NotFound() : Ok(item);
        }

        [HttpPost, Route("")]
        public IHttpActionResult Create(UserWriteRequest req)
        {
            if (req == null || !ModelState.IsValid) return BadRequest(ModelState);
            if (string.IsNullOrWhiteSpace(req.Password) || req.Password.Length < 6)
                return BadRequest("Password is required and must be at least 6 characters.");

            var id = DbHelper.ExecuteInsert(
                @"INSERT INTO users (full_name, email, password_hash, role, phone, status)
                  VALUES (@fullName, @email, @passwordHash, @role, @phone, @status)",
                DbHelper.P("@fullName", req.FullName.Trim()),
                DbHelper.P("@email", req.Email.Trim().ToLowerInvariant()),
                DbHelper.P("@passwordHash", PasswordHasher.Hash(req.Password)),
                DbHelper.P("@role", req.Role.Trim()),
                DbHelper.P("@phone", req.Phone?.Trim()),
                DbHelper.P("@status", req.Status.Trim()));

            return Created($"api/users/{id}", DbHelper.QuerySingle(
                "SELECT id, full_name, email, role, phone, status, created_at FROM users WHERE id = @id",
                Map, DbHelper.P("@id", id)));
        }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, UserWriteRequest req)
        {
            if (req == null || !ModelState.IsValid) return BadRequest(ModelState);

            int affected;
            if (!string.IsNullOrWhiteSpace(req.Password))
            {
                if (req.Password.Length < 6)
                    return BadRequest("Password must be at least 6 characters.");

                affected = DbHelper.ExecuteNonQuery(
                    @"UPDATE users SET full_name=@fullName, email=@email, password_hash=@passwordHash,
                      role=@role, phone=@phone, status=@status WHERE id=@id",
                    DbHelper.P("@id", id),
                    DbHelper.P("@fullName", req.FullName.Trim()),
                    DbHelper.P("@email", req.Email.Trim().ToLowerInvariant()),
                    DbHelper.P("@passwordHash", PasswordHasher.Hash(req.Password)),
                    DbHelper.P("@role", req.Role.Trim()),
                    DbHelper.P("@phone", req.Phone?.Trim()),
                    DbHelper.P("@status", req.Status.Trim()));
            }
            else
            {
                affected = DbHelper.ExecuteNonQuery(
                    @"UPDATE users SET full_name=@fullName, email=@email,
                      role=@role, phone=@phone, status=@status WHERE id=@id",
                    DbHelper.P("@id", id),
                    DbHelper.P("@fullName", req.FullName.Trim()),
                    DbHelper.P("@email", req.Email.Trim().ToLowerInvariant()),
                    DbHelper.P("@role", req.Role.Trim()),
                    DbHelper.P("@phone", req.Phone?.Trim()),
                    DbHelper.P("@status", req.Status.Trim()));
            }

            if (affected == 0) return NotFound();
            return GetById(id);
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            var affected = DbHelper.ExecuteNonQuery("DELETE FROM users WHERE id = @id", DbHelper.P("@id", id));
            if (affected == 0) return NotFound();
            return Content(HttpStatusCode.OK, ApiMessage.Ok("User deleted successfully."));
        }
    }
}
