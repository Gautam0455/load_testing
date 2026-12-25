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
    [JwtAuth, RoutePrefix("api/customers")]
    public class CustomersController : ApiController
    {
        private static CustomerDto Map(IDataRecord r) => new CustomerDto
        {
            Id = DbHelper.GetInt(r, "id"),
            FullName = DbHelper.GetString(r, "full_name"),
            Company = DbHelper.GetString(r, "company"),
            Email = DbHelper.GetString(r, "email"),
            Phone = DbHelper.GetString(r, "phone"),
            City = DbHelper.GetString(r, "city"),
            Address = DbHelper.GetString(r, "address"),
            Segment = DbHelper.GetString(r, "segment"),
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
                where += " AND (full_name LIKE @search OR company LIKE @search OR email LIKE @search OR city LIKE @search OR segment LIKE @search)";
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

            var total = Convert.ToInt32(DbHelper.ExecuteScalar($"SELECT COUNT(1) FROM customers {where}", countParams.ToArray()));
            dataParams.Add(DbHelper.P("@limit", pageSize));
            dataParams.Add(DbHelper.P("@offset", offset));

            var items = DbHelper.Query(
                $"SELECT * FROM customers {where} ORDER BY id DESC OFFSET @offset ROWS FETCH NEXT @limit ROWS ONLY",
                Map, dataParams.ToArray());

            var totalAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM customers"));
            var activeAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM customers WHERE status = 'Active'"));
            var enterprise = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM customers WHERE segment = 'Enterprise'"));

            return Ok(new PagedResult<CustomerDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                Stats = new Dictionary<string, int>
                {
                    { "total", totalAll },
                    { "active", activeAll },
                    { "highlight", enterprise }
                }
            });
        }

        [HttpGet, Route("lookup")]
        public IHttpActionResult Lookup()
        {
            var items = DbHelper.Query(
                "SELECT id, full_name, company FROM customers ORDER BY full_name",
                r => new LookupItem
                {
                    Id = DbHelper.GetInt(r, "id"),
                    Label = DbHelper.GetString(r, "full_name"),
                    Extra = DbHelper.GetString(r, "company")
                });
            return Ok(items);
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            var item = DbHelper.QuerySingle("SELECT * FROM customers WHERE id = @id", Map, DbHelper.P("@id", id));
            return item == null ? (IHttpActionResult)NotFound() : Ok(item);
        }

        [HttpPost, Route("")]
        public IHttpActionResult Create(CustomerWriteRequest req)
        {
            if (req == null || !ModelState.IsValid) return BadRequest(ModelState);

            var id = DbHelper.ExecuteInsert(
                @"INSERT INTO customers (full_name, company, email, phone, city, address, segment, status)
                  VALUES (@fullName, @company, @email, @phone, @city, @address, @segment, @status)",
                DbHelper.P("@fullName", req.FullName.Trim()),
                DbHelper.P("@company", req.Company?.Trim()),
                DbHelper.P("@email", req.Email.Trim().ToLowerInvariant()),
                DbHelper.P("@phone", req.Phone?.Trim()),
                DbHelper.P("@city", req.City?.Trim()),
                DbHelper.P("@address", req.Address?.Trim()),
                DbHelper.P("@segment", req.Segment.Trim()),
                DbHelper.P("@status", req.Status.Trim()));

            return Created($"api/customers/{id}", DbHelper.QuerySingle("SELECT * FROM customers WHERE id = @id", Map, DbHelper.P("@id", id)));
        }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, CustomerWriteRequest req)
        {
            if (req == null || !ModelState.IsValid) return BadRequest(ModelState);

            var affected = DbHelper.ExecuteNonQuery(
                @"UPDATE customers SET full_name=@fullName, company=@company, email=@email,
                  phone=@phone, city=@city, address=@address, segment=@segment, status=@status WHERE id=@id",
                DbHelper.P("@id", id),
                DbHelper.P("@fullName", req.FullName.Trim()),
                DbHelper.P("@company", req.Company?.Trim()),
                DbHelper.P("@email", req.Email.Trim().ToLowerInvariant()),
                DbHelper.P("@phone", req.Phone?.Trim()),
                DbHelper.P("@city", req.City?.Trim()),
                DbHelper.P("@address", req.Address?.Trim()),
                DbHelper.P("@segment", req.Segment.Trim()),
                DbHelper.P("@status", req.Status.Trim()));

            if (affected == 0) return NotFound();
            return GetById(id);
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            var affected = DbHelper.ExecuteNonQuery("DELETE FROM customers WHERE id = @id", DbHelper.P("@id", id));
            if (affected == 0) return NotFound();
            return Content(HttpStatusCode.OK, ApiMessage.Ok("Customer deleted successfully."));
        }
    }
}
