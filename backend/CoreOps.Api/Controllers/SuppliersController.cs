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
    [JwtAuth, RoutePrefix("api/suppliers")]
    public class SuppliersController : ApiController
    {
        private static SupplierDto Map(IDataRecord r) => new SupplierDto
        {
            Id = DbHelper.GetInt(r, "id"),
            CompanyName = DbHelper.GetString(r, "company_name"),
            ContactPerson = DbHelper.GetString(r, "contact_person"),
            Email = DbHelper.GetString(r, "email"),
            Phone = DbHelper.GetString(r, "phone"),
            City = DbHelper.GetString(r, "city"),
            Country = DbHelper.GetString(r, "country"),
            Rating = DbHelper.GetDecimal(r, "rating"),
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
                where += " AND (company_name LIKE @search OR contact_person LIKE @search OR email LIKE @search OR city LIKE @search OR country LIKE @search)";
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

            var total = Convert.ToInt32(DbHelper.ExecuteScalar($"SELECT COUNT(1) FROM suppliers {where}", countParams.ToArray()));
            dataParams.Add(DbHelper.P("@limit", pageSize));
            dataParams.Add(DbHelper.P("@offset", offset));

            var items = DbHelper.Query(
                $"SELECT * FROM suppliers {where} ORDER BY id DESC OFFSET @offset ROWS FETCH NEXT @limit ROWS ONLY",
                Map, dataParams.ToArray());

            var totalAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM suppliers"));
            var activeAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM suppliers WHERE status = 'Active'"));
            var topRated = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM suppliers WHERE rating >= 4.5"));

            return Ok(new PagedResult<SupplierDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                Stats = new Dictionary<string, int>
                {
                    { "total", totalAll },
                    { "active", activeAll },
                    { "highlight", topRated }
                }
            });
        }

        [HttpGet, Route("lookup")]
        public IHttpActionResult Lookup()
        {
            var items = DbHelper.Query(
                "SELECT id, company_name, city FROM suppliers ORDER BY company_name",
                r => new LookupItem
                {
                    Id = DbHelper.GetInt(r, "id"),
                    Label = DbHelper.GetString(r, "company_name"),
                    Extra = DbHelper.GetString(r, "city")
                });
            return Ok(items);
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            var item = DbHelper.QuerySingle("SELECT * FROM suppliers WHERE id = @id", Map, DbHelper.P("@id", id));
            return item == null ? (IHttpActionResult)NotFound() : Ok(item);
        }

        [HttpPost, Route("")]
        public IHttpActionResult Create(SupplierWriteRequest req)
        {
            if (req == null || !ModelState.IsValid) return BadRequest(ModelState);

            var id = DbHelper.ExecuteInsert(
                @"INSERT INTO suppliers (company_name, contact_person, email, phone, city, country, rating, status)
                  VALUES (@companyName, @contactPerson, @email, @phone, @city, @country, @rating, @status)",
                DbHelper.P("@companyName", req.CompanyName.Trim()),
                DbHelper.P("@contactPerson", req.ContactPerson.Trim()),
                DbHelper.P("@email", req.Email.Trim().ToLowerInvariant()),
                DbHelper.P("@phone", req.Phone?.Trim()),
                DbHelper.P("@city", req.City?.Trim()),
                DbHelper.P("@country", req.Country?.Trim()),
                DbHelper.P("@rating", req.Rating),
                DbHelper.P("@status", req.Status.Trim()));

            return Created($"api/suppliers/{id}", DbHelper.QuerySingle("SELECT * FROM suppliers WHERE id = @id", Map, DbHelper.P("@id", id)));
        }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, SupplierWriteRequest req)
        {
            if (req == null || !ModelState.IsValid) return BadRequest(ModelState);

            var affected = DbHelper.ExecuteNonQuery(
                @"UPDATE suppliers SET company_name=@companyName, contact_person=@contactPerson, email=@email,
                  phone=@phone, city=@city, country=@country, rating=@rating, status=@status WHERE id=@id",
                DbHelper.P("@id", id),
                DbHelper.P("@companyName", req.CompanyName.Trim()),
                DbHelper.P("@contactPerson", req.ContactPerson.Trim()),
                DbHelper.P("@email", req.Email.Trim().ToLowerInvariant()),
                DbHelper.P("@phone", req.Phone?.Trim()),
                DbHelper.P("@city", req.City?.Trim()),
                DbHelper.P("@country", req.Country?.Trim()),
                DbHelper.P("@rating", req.Rating),
                DbHelper.P("@status", req.Status.Trim()));

            if (affected == 0) return NotFound();
            return GetById(id);
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            var affected = DbHelper.ExecuteNonQuery("DELETE FROM suppliers WHERE id = @id", DbHelper.P("@id", id));
            if (affected == 0) return NotFound();
            return Content(HttpStatusCode.OK, ApiMessage.Ok("Supplier deleted successfully."));
        }
    }
}
