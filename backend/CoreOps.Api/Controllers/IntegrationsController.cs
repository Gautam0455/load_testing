using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Security.Claims;
using System.Web.Http;
using CoreOps.Api.Infrastructure;
using CoreOps.Api.Models;
using Newtonsoft.Json;

namespace CoreOps.Api.Controllers
{
    [JwtAuth, RoutePrefix("api/integrations")]
    public class IntegrationsController : ApiController
    {
        private static readonly object CacheLock = new object();
        private static DateTime _fxCacheExpiresUtc = DateTime.MinValue;
        private static object _fxCachePayload;

        [HttpPost, Route("payment-verify")]
        public IHttpActionResult VerifyPayment(PaymentVerifyRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Reference))
                return BadRequest("Order or invoice reference is required.");

            var sw = Stopwatch.StartNew();
            var reference = req.Reference.Trim().ToUpperInvariant();

            var invoice = DbHelper.QuerySingle(
                "SELECT TOP 1 invoice_number, amount, status FROM dbo.invoices WHERE invoice_number = @ref",
                r => new
                {
                    Number = DbHelper.GetString(r, "invoice_number"),
                    Amount = DbHelper.GetDecimal(r, "amount"),
                    Status = DbHelper.GetString(r, "status")
                },
                DbHelper.P("@ref", reference));

            var order = invoice == null
                ? DbHelper.QuerySingle(
                    "SELECT TOP 1 order_number, total_amount, payment_status FROM dbo.orders WHERE order_number = @ref",
                    r => new
                    {
                        Number = DbHelper.GetString(r, "order_number"),
                        Amount = DbHelper.GetDecimal(r, "total_amount"),
                        Status = DbHelper.GetString(r, "payment_status")
                    },
                    DbHelper.P("@ref", reference))
                : null;

            sw.Stop();
            var found = invoice != null || order != null;
            var currentStatus = invoice != null ? invoice.Status : (order != null ? order.Status : "Not Found");
            var amount = invoice != null ? invoice.Amount : (order != null ? order.Amount : (req.Amount ?? 0m));
            var verified = found && string.Equals(currentStatus, "Paid", StringComparison.OrdinalIgnoreCase);

            var responsePayload = new
            {
                provider = "WebospherePay Gateway (Mock)",
                reference,
                found,
                verified,
                amount,
                localStatus = currentStatus,
                settlementStatus = !found ? "ReferenceNotFound" : (verified ? "Settled" : (string.Equals(currentStatus, "Partial", StringComparison.OrdinalIgnoreCase) ? "PartiallySettled" : "PendingSettlement")),
                gatewayRef = $"WSPG-{Math.Abs(reference.GetHashCode()) % 1000000:D6}",
                checkedAtUtc = DateTime.UtcNow
            };

            LogIntegration(
                "WebospherePay Gateway",
                "payment-verify",
                reference,
                req,
                responsePayload,
                found ? 200 : 404,
                (int)Math.Max(1, sw.ElapsedMilliseconds),
                found ? "Success" : "NotFound");

            return Ok(responsePayload);
        }

        [HttpPost, Route("shipping-track")]
        public IHttpActionResult TrackShipment(ShippingTrackRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.OrderNumber))
                return BadRequest("Order number is required.");

            var sw = Stopwatch.StartNew();
            var orderNumber = req.OrderNumber.Trim().ToUpperInvariant();

            var order = DbHelper.QuerySingle(
                @"SELECT TOP 1 o.order_number, o.order_date, o.status, c.city
                  FROM dbo.orders o
                  LEFT JOIN dbo.customers c ON c.id = o.customer_id
                  WHERE o.order_number = @num",
                r => new
                {
                    OrderNumber = DbHelper.GetString(r, "order_number"),
                    OrderDate = DbHelper.GetDateString(r, "order_date"),
                    Status = DbHelper.GetString(r, "status"),
                    City = DbHelper.GetString(r, "city") ?? "Destination Hub"
                },
                DbHelper.P("@num", orderNumber));

            sw.Stop();

            if (order == null)
            {
                var notFoundPayload = new
                {
                    provider = "SwiftShip Express API (Mock)",
                    orderNumber,
                    found = false,
                    message = "Order number not found in Webosphere."
                };
                LogIntegration("SwiftShip Express API", "shipping-track", orderNumber, req, notFoundPayload, 404, (int)Math.Max(1, sw.ElapsedMilliseconds), "NotFound");
                return Ok(notFoundPayload);
            }

            string checkpoint;
            int progress;
            switch (order.Status)
            {
                case "Delivered": checkpoint = $"Delivered at {order.City}"; progress = 100; break;
                case "Shipped": checkpoint = $"In transit to {order.City}"; progress = 70; break;
                case "Processing": checkpoint = "Packed & awaiting carrier pickup"; progress = 35; break;
                case "Cancelled": checkpoint = "Shipment cancelled"; progress = 0; break;
                default: checkpoint = "Order registered with warehouse"; progress = 15; break;
            }

            var responsePayload = new
            {
                provider = "SwiftShip Express API (Mock)",
                orderNumber = order.OrderNumber,
                found = true,
                carrier = "SwiftShip Express",
                trackingId = $"SSX-{Math.Abs(order.OrderNumber.GetHashCode()) % 1000000:D6}-IN",
                orderStatus = order.Status,
                progressPercent = progress,
                checkpoint,
                estimatedDelivery = order.OrderDate,
                checkedAtUtc = DateTime.UtcNow
            };

            LogIntegration("SwiftShip Express API", "shipping-track", order.OrderNumber, req, responsePayload, 200, (int)Math.Max(1, sw.ElapsedMilliseconds), "Success");
            return Ok(responsePayload);
        }

        [HttpGet, Route("exchange-rates")]
        public IHttpActionResult ExchangeRates(bool refresh = false)
        {
            var sw = Stopwatch.StartNew();
            object payload;
            var cacheHit = false;

            lock (CacheLock)
            {
                if (!refresh && _fxCachePayload != null && DateTime.UtcNow < _fxCacheExpiresUtc)
                {
                    payload = _fxCachePayload;
                    cacheHit = true;
                }
                else
                {
                    var now = DateTime.UtcNow;
                    payload = new
                    {
                        provider = "GlobalFX Feed (Mock)",
                        baseCurrency = "USD",
                        asOfUtc = now,
                        expiresAtUtc = now.AddMinutes(5),
                        rates = new Dictionary<string, decimal>
                        {
                            { "INR", 84.15m },
                            { "EUR", 0.92m },
                            { "GBP", 0.79m },
                            { "SGD", 1.34m },
                            { "AED", 3.67m },
                            { "JPY", 154.20m }
                        }
                    };
                    _fxCachePayload = payload;
                    _fxCacheExpiresUtc = now.AddMinutes(5);
                }
            }

            sw.Stop();
            LogIntegration(
                "GlobalFX Feed",
                cacheHit ? "exchange-rates-cached" : "exchange-rates",
                "USD",
                new { refresh },
                payload,
                200,
                (int)Math.Max(1, sw.ElapsedMilliseconds),
                "Success");

            return Ok(new { cacheHit, data = payload });
        }

        [HttpGet, Route("logs")]
        public IHttpActionResult Logs(string search = null, string status = null, int page = 1, int pageSize = 10)
        {
            page = Math.Max(1, page);
            pageSize = Math.Min(100, Math.Max(1, pageSize));
            var offset = (page - 1) * pageSize;

            var where = "WHERE 1=1";
            var countParams = new List<SqlParameter>();
            var dataParams = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(search))
            {
                where += " AND (l.provider LIKE @s OR l.operation LIKE @s OR l.reference_code LIKE @s)";
                var pattern = "%" + search.Trim() + "%";
                countParams.Add(DbHelper.P("@s", pattern));
                dataParams.Add(DbHelper.P("@s", pattern));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                where += " AND l.status = @status";
                countParams.Add(DbHelper.P("@status", status.Trim()));
                dataParams.Add(DbHelper.P("@status", status.Trim()));
            }

            var total = Convert.ToInt32(DbHelper.ExecuteScalar($"SELECT COUNT(1) FROM dbo.integration_logs l {where}", countParams.ToArray()));
            dataParams.Add(DbHelper.P("@limit", pageSize));
            dataParams.Add(DbHelper.P("@offset", offset));

            var items = DbHelper.Query(
                $@"SELECT l.*, u.full_name AS created_by_name
                   FROM dbo.integration_logs l
                   LEFT JOIN dbo.users u ON u.id = l.created_by
                   {where}
                   ORDER BY l.id DESC
                   OFFSET @offset ROWS FETCH NEXT @limit ROWS ONLY",
                r => new IntegrationLogDto
                {
                    Id = DbHelper.GetInt(r, "id"),
                    Provider = DbHelper.GetString(r, "provider"),
                    Operation = DbHelper.GetString(r, "operation"),
                    ReferenceCode = DbHelper.GetString(r, "reference_code"),
                    RequestPayload = DbHelper.GetString(r, "request_payload"),
                    ResponsePayload = DbHelper.GetString(r, "response_payload"),
                    StatusCode = DbHelper.GetInt(r, "status_code"),
                    LatencyMs = DbHelper.GetInt(r, "latency_ms"),
                    Status = DbHelper.GetString(r, "status"),
                    CreatedByName = DbHelper.GetString(r, "created_by_name"),
                    CreatedAt = DbHelper.GetDateTime(r, "created_at")
                },
                dataParams.ToArray());

            var totalAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM dbo.integration_logs"));
            var successAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM dbo.integration_logs WHERE status = 'Success'"));

            return Ok(new PagedResult<IntegrationLogDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                Stats = new Dictionary<string, int>
                {
                    { "total", totalAll },
                    { "active", successAll },
                    { "highlight", Math.Max(0, totalAll - successAll) }
                }
            });
        }

        private void LogIntegration(string provider, string operation, string reference, object requestObj, object responseObj, int statusCode, int latencyMs, string status)
        {
            var principal = User as ClaimsPrincipal;
            var userIdStr = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int? userId = int.TryParse(userIdStr, out var uid) ? uid : (int?)null;

            DbHelper.ExecuteNonQuery(
                @"INSERT INTO dbo.integration_logs (provider, operation, reference_code, request_payload, response_payload, status_code, latency_ms, status, created_by)
                  VALUES (@provider, @operation, @reference, @req, @res, @code, @latency, @status, @createdBy)",
                DbHelper.P("@provider", provider),
                DbHelper.P("@operation", operation),
                DbHelper.P("@reference", reference),
                DbHelper.P("@req", JsonConvert.SerializeObject(requestObj)),
                DbHelper.P("@res", JsonConvert.SerializeObject(responseObj)),
                DbHelper.P("@code", statusCode),
                DbHelper.P("@latency", latencyMs),
                DbHelper.P("@status", status),
                DbHelper.P("@createdBy", userId));
        }
    }
}
