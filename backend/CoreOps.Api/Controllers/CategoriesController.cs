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
    [JwtAuth, RoutePrefix("api/categories")]
    public class CategoriesController : ApiController
    {
        private static CategoryDto Map(IDataRecord r) => new CategoryDto
        {
            Id = DbHelper.GetInt(r, "id"),
            Code = DbHelper.GetString(r, "code"),
            Name = DbHelper.GetString(r, "name"),
            Description = DbHelper.GetString(r, "description"),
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
                where += " AND (code LIKE @search OR name LIKE @search OR description LIKE @search)";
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

            var total = Convert.ToInt32(DbHelper.ExecuteScalar($"SELECT COUNT(1) FROM categories {where}", countParams.ToArray()));
            dataParams.Add(DbHelper.P("@limit", pageSize));
            dataParams.Add(DbHelper.P("@offset", offset));

            var items = DbHelper.Query(
                $"SELECT * FROM categories {where} ORDER BY id DESC OFFSET @offset ROWS FETCH NEXT @limit ROWS ONLY",
                Map, dataParams.ToArray());

            var totalAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM categories"));
            var activeAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM categories WHERE status = 'Active'"));
            var products = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM products"));

            return Ok(new PagedResult<CategoryDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                Stats = new Dictionary<string, int>
                {
                    { "total", totalAll },
                    { "active", activeAll },
                    { "highlight", products }
                }
            });
        }

        [HttpGet, Route("lookup")]
        public IHttpActionResult Lookup()
        {
            var items = DbHelper.Query(
                "SELECT id, name, code FROM categories ORDER BY name",
                r => new LookupItem
                {
                    Id = DbHelper.GetInt(r, "id"),
                    Label = DbHelper.GetString(r, "name"),
                    Extra = DbHelper.GetString(r, "code")
                });
            return Ok(items);
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            var item = DbHelper.QuerySingle("SELECT * FROM categories WHERE id = @id", Map, DbHelper.P("@id", id));
            return item == null ? (IHttpActionResult)NotFound() : Ok(item);
        }

        [HttpPost, Route("")]
        public IHttpActionResult Create(CategoryWriteRequest req)
        {
            if (req == null || !ModelState.IsValid) return BadRequest(ModelState);

            var id = DbHelper.ExecuteInsert(
                @"INSERT INTO categories (code, name, description, status)
                  VALUES (@code, @name, @description, @status)",
                DbHelper.P("@code", req.Code.Trim().ToUpperInvariant()),
                DbHelper.P("@name", req.Name.Trim()),
                DbHelper.P("@description", req.Description?.Trim()),
                DbHelper.P("@status", req.Status.Trim()));

            return Created($"api/categories/{id}", DbHelper.QuerySingle("SELECT * FROM categories WHERE id = @id", Map, DbHelper.P("@id", id)));
        }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, CategoryWriteRequest req)
        {
            if (req == null || !ModelState.IsValid) return BadRequest(ModelState);

            var affected = DbHelper.ExecuteNonQuery(
                "UPDATE categories SET code=@code, name=@name, description=@description, status=@status WHERE id=@id",
                DbHelper.P("@id", id),
                DbHelper.P("@code", req.Code.Trim().ToUpperInvariant()),
                DbHelper.P("@name", req.Name.Trim()),
                DbHelper.P("@description", req.Description?.Trim()),
                DbHelper.P("@status", req.Status.Trim()));

            if (affected == 0) return NotFound();
            return GetById(id);
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            var affected = DbHelper.ExecuteNonQuery("DELETE FROM categories WHERE id = @id", DbHelper.P("@id", id));
            if (affected == 0) return NotFound();
            return Content(HttpStatusCode.OK, ApiMessage.Ok("Category deleted successfully."));
        }
    }
}
