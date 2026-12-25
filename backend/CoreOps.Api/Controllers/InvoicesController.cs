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
    [JwtAuth, RoutePrefix("api/invoices")]
    public class InvoicesController : ApiController
    {
        private const string SelectSql =
            @"SELECT i.*, o.order_number, c.full_name AS customer_name
              FROM invoices i
              LEFT JOIN orders o ON o.id = i.order_id
              LEFT JOIN customers c ON c.id = i.customer_id";

        private static InvoiceDto Map(IDataRecord r) => new InvoiceDto
        {
            Id = DbHelper.GetInt(r, "id"),
            InvoiceNumber = DbHelper.GetString(r, "invoice_number"),
            OrderId = DbHelper.GetInt(r, "order_id"),
            OrderNumber = DbHelper.GetString(r, "order_number"),
            CustomerId = DbHelper.GetInt(r, "customer_id"),
            CustomerName = DbHelper.GetString(r, "customer_name"),
            IssueDate = DbHelper.GetDateString(r, "issue_date"),
            DueDate = DbHelper.GetDateString(r, "due_date"),
            Amount = DbHelper.GetDecimal(r, "amount"),
            TaxAmount = DbHelper.GetDecimal(r, "tax_amount"),
            Status = DbHelper.GetString(r, "status"),
            Notes = DbHelper.GetString(r, "notes"),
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
                where += " AND (i.invoice_number LIKE @search OR o.order_number LIKE @search OR c.full_name LIKE @search)";
                var pattern = "%" + search.Trim() + "%";
                countParams.Add(DbHelper.P("@search", pattern));
                dataParams.Add(DbHelper.P("@search", pattern));
            }
            if (!string.IsNullOrWhiteSpace(status))
            {
                where += " AND i.status = @status";
                countParams.Add(DbHelper.P("@status", status.Trim()));
                dataParams.Add(DbHelper.P("@status", status.Trim()));
            }

            var total = Convert.ToInt32(DbHelper.ExecuteScalar(
                $@"SELECT COUNT(1) FROM invoices i
                   LEFT JOIN orders o ON o.id = i.order_id
                   LEFT JOIN customers c ON c.id = i.customer_id {where}",
                countParams.ToArray()));
            dataParams.Add(DbHelper.P("@limit", pageSize));
            dataParams.Add(DbHelper.P("@offset", offset));

            var items = DbHelper.Query(
                $"{SelectSql} {where} ORDER BY i.id DESC OFFSET @offset ROWS FETCH NEXT @limit ROWS ONLY",
                Map, dataParams.ToArray());

            var totalAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM invoices"));
            var paid = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM invoices WHERE status = 'Paid'"));
            var overdue = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM invoices WHERE status = 'Overdue'"));

            return Ok(new PagedResult<InvoiceDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                Stats = new Dictionary<string, int>
                {
                    { "total", totalAll },
                    { "active", paid },
                    { "highlight", overdue }
                }
            });
        }

        [HttpGet, Route("lookup")]
        public IHttpActionResult Lookup()
        {
            var items = DbHelper.Query(
                "SELECT id, invoice_number, status FROM invoices ORDER BY id DESC",
                r => new LookupItem
                {
                    Id = DbHelper.GetInt(r, "id"),
                    Label = DbHelper.GetString(r, "invoice_number"),
                    Extra = DbHelper.GetString(r, "status")
                });
            return Ok(items);
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            var item = DbHelper.QuerySingle($"{SelectSql} WHERE i.id = @id", Map, DbHelper.P("@id", id));
            return item == null ? (IHttpActionResult)NotFound() : Ok(item);
        }

        [HttpPost, Route("")]
        public IHttpActionResult Create(InvoiceWriteRequest req)
        {
            if (req == null || !ModelState.IsValid) return BadRequest(ModelState);
            if (!DateTime.TryParse(req.IssueDate, out var issueDate)) return BadRequest("Invalid issue date.");
            if (!DateTime.TryParse(req.DueDate, out var dueDate)) return BadRequest("Invalid due date.");

            var id = DbHelper.ExecuteInsert(
                @"INSERT INTO invoices (invoice_number, order_id, customer_id, issue_date, due_date, amount, tax_amount, status, notes)
                  VALUES (@num, @orderId, @custId, @issueDate, @dueDate, @amount, @tax, @status, @notes)",
                DbHelper.P("@num", req.InvoiceNumber.Trim().ToUpperInvariant()),
                DbHelper.P("@orderId", req.OrderId),
                DbHelper.P("@custId", req.CustomerId),
                DbHelper.P("@issueDate", issueDate.ToString("yyyy-MM-dd")),
                DbHelper.P("@dueDate", dueDate.ToString("yyyy-MM-dd")),
                DbHelper.P("@amount", req.Amount),
                DbHelper.P("@tax", req.TaxAmount),
                DbHelper.P("@status", req.Status.Trim()),
                DbHelper.P("@notes", req.Notes?.Trim()));

            return Created($"api/invoices/{id}", DbHelper.QuerySingle($"{SelectSql} WHERE i.id = @id", Map, DbHelper.P("@id", id)));
        }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, InvoiceWriteRequest req)
        {
            if (req == null || !ModelState.IsValid) return BadRequest(ModelState);
            if (!DateTime.TryParse(req.IssueDate, out var issueDate)) return BadRequest("Invalid issue date.");
            if (!DateTime.TryParse(req.DueDate, out var dueDate)) return BadRequest("Invalid due date.");

            var affected = DbHelper.ExecuteNonQuery(
                @"UPDATE invoices SET invoice_number=@num, order_id=@orderId, customer_id=@custId,
                  issue_date=@issueDate, due_date=@dueDate, amount=@amount, tax_amount=@tax, status=@status, notes=@notes
                  WHERE id=@id",
                DbHelper.P("@id", id),
                DbHelper.P("@num", req.InvoiceNumber.Trim().ToUpperInvariant()),
                DbHelper.P("@orderId", req.OrderId),
                DbHelper.P("@custId", req.CustomerId),
                DbHelper.P("@issueDate", issueDate.ToString("yyyy-MM-dd")),
                DbHelper.P("@dueDate", dueDate.ToString("yyyy-MM-dd")),
                DbHelper.P("@amount", req.Amount),
                DbHelper.P("@tax", req.TaxAmount),
                DbHelper.P("@status", req.Status.Trim()),
                DbHelper.P("@notes", req.Notes?.Trim()));

            if (affected == 0) return NotFound();
            return GetById(id);
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            var affected = DbHelper.ExecuteNonQuery("DELETE FROM invoices WHERE id = @id", DbHelper.P("@id", id));
            if (affected == 0) return NotFound();
            return Content(HttpStatusCode.OK, ApiMessage.Ok("Invoice deleted successfully."));
        }
    }
}
