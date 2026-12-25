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
    [JwtAuth, RoutePrefix("api/orders")]
    public class OrdersController : ApiController
    {
        private const string SelectSql =
            @"SELECT o.*, c.full_name AS customer_name
              FROM orders o
              LEFT JOIN customers c ON c.id = o.customer_id";

        private static OrderDto Map(IDataRecord r) => new OrderDto
        {
            Id = DbHelper.GetInt(r, "id"),
            OrderNumber = DbHelper.GetString(r, "order_number"),
            CustomerId = DbHelper.GetInt(r, "customer_id"),
            CustomerName = DbHelper.GetString(r, "customer_name"),
            OrderDate = DbHelper.GetDateString(r, "order_date"),
            TotalAmount = DbHelper.GetDecimal(r, "total_amount"),
            PaymentStatus = DbHelper.GetString(r, "payment_status"),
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
                where += " AND (o.order_number LIKE @search OR c.full_name LIKE @search OR o.payment_status LIKE @search OR o.notes LIKE @search)";
                var pattern = "%" + search.Trim() + "%";
                countParams.Add(DbHelper.P("@search", pattern));
                dataParams.Add(DbHelper.P("@search", pattern));
            }
            if (!string.IsNullOrWhiteSpace(status))
            {
                where += " AND o.status = @status";
                countParams.Add(DbHelper.P("@status", status.Trim()));
                dataParams.Add(DbHelper.P("@status", status.Trim()));
            }

            var total = Convert.ToInt32(DbHelper.ExecuteScalar(
                $"SELECT COUNT(1) FROM orders o LEFT JOIN customers c ON c.id = o.customer_id {where}",
                countParams.ToArray()));
            dataParams.Add(DbHelper.P("@limit", pageSize));
            dataParams.Add(DbHelper.P("@offset", offset));

            var items = DbHelper.Query(
                $"{SelectSql} {where} ORDER BY o.id DESC OFFSET @offset ROWS FETCH NEXT @limit ROWS ONLY",
                Map, dataParams.ToArray());

            var totalAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM orders"));
            var activeAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM orders WHERE status IN ('New','Processing','Shipped')"));
            var delivered = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM orders WHERE status = 'Delivered'"));

            return Ok(new PagedResult<OrderDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                Stats = new Dictionary<string, int>
                {
                    { "total", totalAll },
                    { "active", activeAll },
                    { "highlight", delivered }
                }
            });
        }

        [HttpGet, Route("lookup")]
        public IHttpActionResult Lookup()
        {
            var items = DbHelper.Query(
                "SELECT o.id, o.order_number, c.full_name FROM orders o LEFT JOIN customers c ON c.id = o.customer_id ORDER BY o.id DESC",
                r => new LookupItem
                {
                    Id = DbHelper.GetInt(r, "id"),
                    Label = DbHelper.GetString(r, "order_number"),
                    Extra = DbHelper.GetString(r, "full_name")
                });
            return Ok(items);
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            var item = DbHelper.QuerySingle($"{SelectSql} WHERE o.id = @id", Map, DbHelper.P("@id", id));
            return item == null ? (IHttpActionResult)NotFound() : Ok(item);
        }

        [HttpPost, Route("")]
        public IHttpActionResult Create(OrderWriteRequest req)
        {
            if (req == null || !ModelState.IsValid) return BadRequest(ModelState);
            if (!DateTime.TryParse(req.OrderDate, out var orderDate)) return BadRequest("Invalid order date.");

            var id = DbHelper.ExecuteInsert(
                @"INSERT INTO orders (order_number, customer_id, order_date, total_amount, payment_status, status, notes)
                  VALUES (@num, @custId, @orderDate, @amount, @payStatus, @status, @notes)",
                DbHelper.P("@num", req.OrderNumber.Trim().ToUpperInvariant()),
                DbHelper.P("@custId", req.CustomerId),
                DbHelper.P("@orderDate", orderDate.ToString("yyyy-MM-dd")),
                DbHelper.P("@amount", req.TotalAmount),
                DbHelper.P("@payStatus", req.PaymentStatus.Trim()),
                DbHelper.P("@status", req.Status.Trim()),
                DbHelper.P("@notes", req.Notes?.Trim()));

            return Created($"api/orders/{id}", DbHelper.QuerySingle($"{SelectSql} WHERE o.id = @id", Map, DbHelper.P("@id", id)));
        }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, OrderWriteRequest req)
        {
            if (req == null || !ModelState.IsValid) return BadRequest(ModelState);
            if (!DateTime.TryParse(req.OrderDate, out var orderDate)) return BadRequest("Invalid order date.");

            var affected = DbHelper.ExecuteNonQuery(
                @"UPDATE orders SET order_number=@num, customer_id=@custId, order_date=@orderDate,
                  total_amount=@amount, payment_status=@payStatus, status=@status, notes=@notes WHERE id=@id",
                DbHelper.P("@id", id),
                DbHelper.P("@num", req.OrderNumber.Trim().ToUpperInvariant()),
                DbHelper.P("@custId", req.CustomerId),
                DbHelper.P("@orderDate", orderDate.ToString("yyyy-MM-dd")),
                DbHelper.P("@amount", req.TotalAmount),
                DbHelper.P("@payStatus", req.PaymentStatus.Trim()),
                DbHelper.P("@status", req.Status.Trim()),
                DbHelper.P("@notes", req.Notes?.Trim()));

            if (affected == 0) return NotFound();
            return GetById(id);
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            var affected = DbHelper.ExecuteNonQuery("DELETE FROM orders WHERE id = @id", DbHelper.P("@id", id));
            if (affected == 0) return NotFound();
            return Content(HttpStatusCode.OK, ApiMessage.Ok("Order deleted successfully."));
        }
    }
}
