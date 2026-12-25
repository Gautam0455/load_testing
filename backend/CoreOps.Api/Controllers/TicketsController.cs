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
    [JwtAuth, RoutePrefix("api/tickets")]
    public class TicketsController : ApiController
    {
        private const string SelectSql =
            @"SELECT t.*, c.full_name AS customer_name, e.full_name AS employee_name
              FROM tickets t
              LEFT JOIN customers c ON c.id = t.customer_id
              LEFT JOIN employees e ON e.id = t.employee_id";

        private static TicketDto Map(IDataRecord r) => new TicketDto
        {
            Id = DbHelper.GetInt(r, "id"),
            TicketCode = DbHelper.GetString(r, "ticket_code"),
            CustomerId = DbHelper.GetInt(r, "customer_id"),
            CustomerName = DbHelper.GetString(r, "customer_name"),
            EmployeeId = DbHelper.GetNullableInt(r, "employee_id"),
            EmployeeName = DbHelper.GetString(r, "employee_name"),
            Subject = DbHelper.GetString(r, "subject"),
            Category = DbHelper.GetString(r, "category"),
            Priority = DbHelper.GetString(r, "priority"),
            Status = DbHelper.GetString(r, "status"),
            Description = DbHelper.GetString(r, "description"),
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
                where += " AND (t.ticket_code LIKE @search OR t.subject LIKE @search OR c.full_name LIKE @search OR e.full_name LIKE @search OR t.category LIKE @search)";
                var pattern = "%" + search.Trim() + "%";
                countParams.Add(DbHelper.P("@search", pattern));
                dataParams.Add(DbHelper.P("@search", pattern));
            }
            if (!string.IsNullOrWhiteSpace(status))
            {
                where += " AND t.status = @status";
                countParams.Add(DbHelper.P("@status", status.Trim()));
                dataParams.Add(DbHelper.P("@status", status.Trim()));
            }

            var total = Convert.ToInt32(DbHelper.ExecuteScalar(
                $@"SELECT COUNT(1) FROM tickets t
                   LEFT JOIN customers c ON c.id = t.customer_id
                   LEFT JOIN employees e ON e.id = t.employee_id {where}",
                countParams.ToArray()));
            dataParams.Add(DbHelper.P("@limit", pageSize));
            dataParams.Add(DbHelper.P("@offset", offset));

            var items = DbHelper.Query(
                $"{SelectSql} {where} ORDER BY t.id DESC OFFSET @offset ROWS FETCH NEXT @limit ROWS ONLY",
                Map, dataParams.ToArray());

            var totalAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM tickets"));
            var open = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM tickets WHERE status IN ('Open','In Progress')"));
            var highPriority = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM tickets WHERE priority = 'High' AND status NOT IN ('Resolved','Closed')"));

            return Ok(new PagedResult<TicketDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                Stats = new Dictionary<string, int>
                {
                    { "total", totalAll },
                    { "active", open },
                    { "highlight", highPriority }
                }
            });
        }

        [HttpGet, Route("lookup")]
        public IHttpActionResult Lookup()
        {
            var items = DbHelper.Query(
                "SELECT id, ticket_code, subject FROM tickets ORDER BY id DESC",
                r => new LookupItem
                {
                    Id = DbHelper.GetInt(r, "id"),
                    Label = DbHelper.GetString(r, "ticket_code"),
                    Extra = DbHelper.GetString(r, "subject")
                });
            return Ok(items);
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            var item = DbHelper.QuerySingle($"{SelectSql} WHERE t.id = @id", Map, DbHelper.P("@id", id));
            return item == null ? (IHttpActionResult)NotFound() : Ok(item);
        }

        [HttpPost, Route("")]
        public IHttpActionResult Create(TicketWriteRequest req)
        {
            if (req == null || !ModelState.IsValid) return BadRequest(ModelState);

            var empId = (req.EmployeeId.HasValue && req.EmployeeId.Value > 0) ? (object)req.EmployeeId.Value : null;
            var id = DbHelper.ExecuteInsert(
                @"INSERT INTO tickets (ticket_code, customer_id, employee_id, subject, category, priority, status, description)
                  VALUES (@code, @custId, @empId, @subject, @category, @priority, @status, @description)",
                DbHelper.P("@code", req.TicketCode.Trim().ToUpperInvariant()),
                DbHelper.P("@custId", req.CustomerId),
                DbHelper.P("@empId", empId),
                DbHelper.P("@subject", req.Subject.Trim()),
                DbHelper.P("@category", req.Category.Trim()),
                DbHelper.P("@priority", req.Priority.Trim()),
                DbHelper.P("@status", req.Status.Trim()),
                DbHelper.P("@description", req.Description?.Trim()));

            return Created($"api/tickets/{id}", DbHelper.QuerySingle($"{SelectSql} WHERE t.id = @id", Map, DbHelper.P("@id", id)));
        }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, TicketWriteRequest req)
        {
            if (req == null || !ModelState.IsValid) return BadRequest(ModelState);

            var empId = (req.EmployeeId.HasValue && req.EmployeeId.Value > 0) ? (object)req.EmployeeId.Value : null;
            var affected = DbHelper.ExecuteNonQuery(
                @"UPDATE tickets SET ticket_code=@code, customer_id=@custId, employee_id=@empId,
                  subject=@subject, category=@category, priority=@priority, status=@status, description=@description
                  WHERE id=@id",
                DbHelper.P("@id", id),
                DbHelper.P("@code", req.TicketCode.Trim().ToUpperInvariant()),
                DbHelper.P("@custId", req.CustomerId),
                DbHelper.P("@empId", empId),
                DbHelper.P("@subject", req.Subject.Trim()),
                DbHelper.P("@category", req.Category.Trim()),
                DbHelper.P("@priority", req.Priority.Trim()),
                DbHelper.P("@status", req.Status.Trim()),
                DbHelper.P("@description", req.Description?.Trim()));

            if (affected == 0) return NotFound();
            return GetById(id);
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            var affected = DbHelper.ExecuteNonQuery("DELETE FROM tickets WHERE id = @id", DbHelper.P("@id", id));
            if (affected == 0) return NotFound();
            return Content(HttpStatusCode.OK, ApiMessage.Ok("Ticket deleted successfully."));
        }
    }
}
