using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web.Http;
using CoreOps.Api.Infrastructure;
using CoreOps.Api.Models;
using Newtonsoft.Json;

namespace CoreOps.Api.Controllers
{
    [JwtAuth, RoutePrefix("api/reports")]
    public class ReportsController : ApiController
    {
        [HttpGet, Route("sales")]
        public IHttpActionResult Sales(string fromDate = null, string toDate = null, string status = null)
        {
            return Ok(BuildSalesReport(fromDate, toDate, status));
        }

        [HttpGet, Route("invoices")]
        public IHttpActionResult Invoices(string status = null)
        {
            return Ok(BuildInvoicesReport(status));
        }

        [HttpGet, Route("inventory")]
        public IHttpActionResult Inventory(string status = null)
        {
            return Ok(BuildInventoryReport(status));
        }

        [HttpGet, Route("tickets")]
        public IHttpActionResult Tickets(string status = null, string priority = null)
        {
            return Ok(BuildTicketsReport(status, priority));
        }

        [HttpGet, Route("employees")]
        public IHttpActionResult Employees(string status = null)
        {
            return Ok(BuildEmployeesReport(status));
        }

        [HttpGet, Route("export/{type}")]
        public HttpResponseMessage Export(string type, string format = "csv", string fromDate = null, string toDate = null, string status = null, string priority = null)
        {
            ReportResultDto report;
            switch ((type ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "sales": report = BuildSalesReport(fromDate, toDate, status); break;
                case "invoices": report = BuildInvoicesReport(status); break;
                case "inventory": report = BuildInventoryReport(status); break;
                case "tickets": report = BuildTicketsReport(status, priority); break;
                case "employees": report = BuildEmployeesReport(status); break;
                default:
                    return Request.CreateResponse(HttpStatusCode.NotFound, new { message = "Unknown report type." });
            }

            var fmt = (format ?? "csv").Trim().ToLowerInvariant();
            var timestamp = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);

            if (fmt == "json")
            {
                var json = JsonConvert.SerializeObject(report, Formatting.Indented);
                var resp = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };
                resp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = $"webosphere-{report.ReportType}-{timestamp}.json"
                };
                return resp;
            }

            var csv = BuildCsv(report);
            var csvResp = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(csv, Encoding.UTF8, "text/csv")
            };
            csvResp.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = $"webosphere-{report.ReportType}-{timestamp}.csv"
            };
            return csvResp;
        }

        private static ReportResultDto BuildSalesReport(string fromDate, string toDate, string status)
        {
            var where = "WHERE 1=1";
            var parameters = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(fromDate) && DateTime.TryParse(fromDate, out var fromDt))
            {
                where += " AND o.order_date >= @fromDate";
                parameters.Add(DbHelper.P("@fromDate", fromDt.ToString("yyyy-MM-dd")));
            }
            if (!string.IsNullOrWhiteSpace(toDate) && DateTime.TryParse(toDate, out var toDt))
            {
                where += " AND o.order_date <= @toDate";
                parameters.Add(DbHelper.P("@toDate", toDt.ToString("yyyy-MM-dd")));
            }
            if (!string.IsNullOrWhiteSpace(status))
            {
                where += " AND o.status = @status";
                parameters.Add(DbHelper.P("@status", status.Trim()));
            }

            var rows = DbHelper.Query(
                $@"SELECT o.order_number, c.full_name AS customer_name, c.segment, o.order_date,
                          o.total_amount, o.payment_status, o.status,
                          ISNULL((SELECT COUNT(1) FROM dbo.invoices i WHERE i.order_id = o.id), 0) AS invoice_count
                   FROM dbo.orders o
                   LEFT JOIN dbo.customers c ON c.id = o.customer_id
                   {where}
                   ORDER BY o.order_date DESC, o.id DESC",
                r => new Dictionary<string, object>
                {
                    { "orderNumber", DbHelper.GetString(r, "order_number") },
                    { "customerName", DbHelper.GetString(r, "customer_name") },
                    { "segment", DbHelper.GetString(r, "segment") },
                    { "orderDate", DbHelper.GetDateString(r, "order_date") },
                    { "totalAmount", DbHelper.GetDecimal(r, "total_amount") },
                    { "paymentStatus", DbHelper.GetString(r, "payment_status") },
                    { "status", DbHelper.GetString(r, "status") },
                    { "invoiceCount", DbHelper.GetInt(r, "invoice_count") }
                },
                parameters.ToArray());

            var totalRevenue = rows.Where(x => !string.Equals(Convert.ToString(x["status"]), "Cancelled", StringComparison.OrdinalIgnoreCase))
                                   .Sum(x => Convert.ToDecimal(x["totalAmount"]));
            var paidCount = rows.Count(x => string.Equals(Convert.ToString(x["paymentStatus"]), "Paid", StringComparison.OrdinalIgnoreCase));

            return new ReportResultDto
            {
                ReportType = "sales",
                Title = "Sales & Orders Report",
                GeneratedAt = DateTime.UtcNow,
                Columns = new List<string> { "orderNumber", "customerName", "segment", "orderDate", "totalAmount", "paymentStatus", "status", "invoiceCount" },
                Rows = rows,
                Summary = new Dictionary<string, object>
                {
                    { "totalOrders", rows.Count },
                    { "activeRevenue", totalRevenue },
                    { "paidOrders", paidCount },
                    { "averageOrderValue", rows.Count > 0 ? Math.Round(totalRevenue / Math.Max(1, rows.Count(x => !string.Equals(Convert.ToString(x["status"]), "Cancelled", StringComparison.OrdinalIgnoreCase))), 2) : 0m }
                }
            };
        }

        private static ReportResultDto BuildInvoicesReport(string status)
        {
            var where = "WHERE 1=1";
            var parameters = new List<SqlParameter>();
            if (!string.IsNullOrWhiteSpace(status))
            {
                where += " AND i.status = @status";
                parameters.Add(DbHelper.P("@status", status.Trim()));
            }

            var rows = DbHelper.Query(
                $@"SELECT i.invoice_number, o.order_number, c.full_name AS customer_name,
                          i.issue_date, i.due_date, i.amount, i.tax_amount,
                          (i.amount + i.tax_amount) AS grand_total, i.status,
                          CASE WHEN i.status IN ('Unpaid','Partial','Overdue') AND i.due_date < CAST(GETUTCDATE() AS DATE)
                               THEN DATEDIFF(DAY, i.due_date, CAST(GETUTCDATE() AS DATE)) ELSE 0 END AS days_overdue
                   FROM dbo.invoices i
                   LEFT JOIN dbo.orders o ON o.id = i.order_id
                   LEFT JOIN dbo.customers c ON c.id = i.customer_id
                   {where}
                   ORDER BY i.due_date ASC, i.id DESC",
                r => new Dictionary<string, object>
                {
                    { "invoiceNumber", DbHelper.GetString(r, "invoice_number") },
                    { "orderNumber", DbHelper.GetString(r, "order_number") },
                    { "customerName", DbHelper.GetString(r, "customer_name") },
                    { "issueDate", DbHelper.GetDateString(r, "issue_date") },
                    { "dueDate", DbHelper.GetDateString(r, "due_date") },
                    { "amount", DbHelper.GetDecimal(r, "amount") },
                    { "taxAmount", DbHelper.GetDecimal(r, "tax_amount") },
                    { "grandTotal", DbHelper.GetDecimal(r, "grand_total") },
                    { "status", DbHelper.GetString(r, "status") },
                    { "daysOverdue", DbHelper.GetInt(r, "days_overdue") }
                },
                parameters.ToArray());

            return new ReportResultDto
            {
                ReportType = "invoices",
                Title = "Invoices & Collections Report",
                GeneratedAt = DateTime.UtcNow,
                Columns = new List<string> { "invoiceNumber", "orderNumber", "customerName", "issueDate", "dueDate", "amount", "taxAmount", "grandTotal", "status", "daysOverdue" },
                Rows = rows,
                Summary = new Dictionary<string, object>
                {
                    { "totalInvoices", rows.Count },
                    { "totalBilled", rows.Sum(x => Convert.ToDecimal(x["amount"])) },
                    { "totalTax", rows.Sum(x => Convert.ToDecimal(x["taxAmount"])) },
                    { "paidTotal", rows.Where(x => string.Equals(Convert.ToString(x["status"]), "Paid", StringComparison.OrdinalIgnoreCase)).Sum(x => Convert.ToDecimal(x["amount"])) },
                    { "overdueCount", rows.Count(x => Convert.ToInt32(x["daysOverdue"]) > 0 || string.Equals(Convert.ToString(x["status"]), "Overdue", StringComparison.OrdinalIgnoreCase)) }
                }
            };
        }

        private static ReportResultDto BuildInventoryReport(string status)
        {
            var where = "WHERE 1=1";
            var parameters = new List<SqlParameter>();
            if (!string.IsNullOrWhiteSpace(status))
            {
                where += " AND p.status = @status";
                parameters.Add(DbHelper.P("@status", status.Trim()));
            }

            var rows = DbHelper.Query(
                $@"SELECT p.sku, p.name, c.name AS category_name, s.company_name AS supplier_name,
                          p.unit_price, p.stock_qty, p.reorder_level,
                          (p.unit_price * p.stock_qty) AS stock_value,
                          CASE WHEN p.stock_qty <= p.reorder_level THEN 'Reorder Needed' ELSE 'Healthy' END AS stock_health,
                          p.status
                   FROM dbo.products p
                   LEFT JOIN dbo.categories c ON c.id = p.category_id
                   LEFT JOIN dbo.suppliers s ON s.id = p.supplier_id
                   {where}
                   ORDER BY stock_value DESC, p.name ASC",
                r => new Dictionary<string, object>
                {
                    { "sku", DbHelper.GetString(r, "sku") },
                    { "name", DbHelper.GetString(r, "name") },
                    { "categoryName", DbHelper.GetString(r, "category_name") },
                    { "supplierName", DbHelper.GetString(r, "supplier_name") },
                    { "unitPrice", DbHelper.GetDecimal(r, "unit_price") },
                    { "stockQty", DbHelper.GetInt(r, "stock_qty") },
                    { "reorderLevel", DbHelper.GetInt(r, "reorder_level") },
                    { "stockValue", DbHelper.GetDecimal(r, "stock_value") },
                    { "stockHealth", DbHelper.GetString(r, "stock_health") },
                    { "status", DbHelper.GetString(r, "status") }
                },
                parameters.ToArray());

            return new ReportResultDto
            {
                ReportType = "inventory",
                Title = "Inventory Valuation & Reorder Report",
                GeneratedAt = DateTime.UtcNow,
                Columns = new List<string> { "sku", "name", "categoryName", "supplierName", "unitPrice", "stockQty", "reorderLevel", "stockValue", "stockHealth", "status" },
                Rows = rows,
                Summary = new Dictionary<string, object>
                {
                    { "totalSkus", rows.Count },
                    { "totalUnits", rows.Sum(x => Convert.ToInt32(x["stockQty"])) },
                    { "totalStockValue", rows.Sum(x => Convert.ToDecimal(x["stockValue"])) },
                    { "reorderAlerts", rows.Count(x => string.Equals(Convert.ToString(x["stockHealth"]), "Reorder Needed", StringComparison.OrdinalIgnoreCase)) }
                }
            };
        }

        private static ReportResultDto BuildTicketsReport(string status, string priority)
        {
            var where = "WHERE 1=1";
            var parameters = new List<SqlParameter>();
            if (!string.IsNullOrWhiteSpace(status))
            {
                where += " AND t.status = @status";
                parameters.Add(DbHelper.P("@status", status.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(priority))
            {
                where += " AND t.priority = @priority";
                parameters.Add(DbHelper.P("@priority", priority.Trim()));
            }

            var rows = DbHelper.Query(
                $@"SELECT t.ticket_code, t.subject, c.full_name AS customer_name,
                          ISNULL(e.full_name, 'Unassigned') AS assignee_name,
                          t.category, t.priority, t.status, t.created_at
                   FROM dbo.tickets t
                   LEFT JOIN dbo.customers c ON c.id = t.customer_id
                   LEFT JOIN dbo.employees e ON e.id = t.employee_id
                   {where}
                   ORDER BY t.created_at DESC",
                r => new Dictionary<string, object>
                {
                    { "ticketCode", DbHelper.GetString(r, "ticket_code") },
                    { "subject", DbHelper.GetString(r, "subject") },
                    { "customerName", DbHelper.GetString(r, "customer_name") },
                    { "assigneeName", DbHelper.GetString(r, "assignee_name") },
                    { "category", DbHelper.GetString(r, "category") },
                    { "priority", DbHelper.GetString(r, "priority") },
                    { "status", DbHelper.GetString(r, "status") },
                    { "createdAt", DbHelper.GetDateTime(r, "created_at").ToString("yyyy-MM-dd HH:mm") }
                },
                parameters.ToArray());

            return new ReportResultDto
            {
                ReportType = "tickets",
                Title = "Support Tickets SLA Report",
                GeneratedAt = DateTime.UtcNow,
                Columns = new List<string> { "ticketCode", "subject", "customerName", "assigneeName", "category", "priority", "status", "createdAt" },
                Rows = rows,
                Summary = new Dictionary<string, object>
                {
                    { "totalTickets", rows.Count },
                    { "openCount", rows.Count(x => string.Equals(Convert.ToString(x["status"]), "Open", StringComparison.OrdinalIgnoreCase) || string.Equals(Convert.ToString(x["status"]), "In Progress", StringComparison.OrdinalIgnoreCase)) },
                    { "highPriorityCount", rows.Count(x => string.Equals(Convert.ToString(x["priority"]), "High", StringComparison.OrdinalIgnoreCase)) },
                    { "resolvedCount", rows.Count(x => string.Equals(Convert.ToString(x["status"]), "Resolved", StringComparison.OrdinalIgnoreCase) || string.Equals(Convert.ToString(x["status"]), "Closed", StringComparison.OrdinalIgnoreCase)) }
                }
            };
        }

        private static ReportResultDto BuildEmployeesReport(string status)
        {
            var where = "WHERE 1=1";
            var parameters = new List<SqlParameter>();
            if (!string.IsNullOrWhiteSpace(status))
            {
                where += " AND e.status = @status";
                parameters.Add(DbHelper.P("@status", status.Trim()));
            }

            var rows = DbHelper.Query(
                $@"SELECT e.employee_code, e.full_name, d.name AS department_name, d.code AS department_code,
                          e.designation, e.salary, e.hire_date, e.status,
                          ISNULL((SELECT COUNT(1) FROM dbo.tickets t WHERE t.employee_id = e.id AND t.status IN ('Open','In Progress')), 0) AS active_tickets
                   FROM dbo.employees e
                   LEFT JOIN dbo.departments d ON d.id = e.department_id
                   {where}
                   ORDER BY d.name ASC, e.salary DESC",
                r => new Dictionary<string, object>
                {
                    { "employeeCode", DbHelper.GetString(r, "employee_code") },
                    { "fullName", DbHelper.GetString(r, "full_name") },
                    { "departmentCode", DbHelper.GetString(r, "department_code") },
                    { "departmentName", DbHelper.GetString(r, "department_name") },
                    { "designation", DbHelper.GetString(r, "designation") },
                    { "salary", DbHelper.GetDecimal(r, "salary") },
                    { "hireDate", DbHelper.GetDateString(r, "hire_date") },
                    { "activeTickets", DbHelper.GetInt(r, "active_tickets") },
                    { "status", DbHelper.GetString(r, "status") }
                },
                parameters.ToArray());

            return new ReportResultDto
            {
                ReportType = "employees",
                Title = "Employees & Payroll Summary Report",
                GeneratedAt = DateTime.UtcNow,
                Columns = new List<string> { "employeeCode", "fullName", "departmentCode", "departmentName", "designation", "salary", "hireDate", "activeTickets", "status" },
                Rows = rows,
                Summary = new Dictionary<string, object>
                {
                    { "totalEmployees", rows.Count },
                    { "totalPayroll", rows.Sum(x => Convert.ToDecimal(x["salary"])) },
                    { "averageSalary", rows.Count > 0 ? Math.Round(rows.Average(x => Convert.ToDecimal(x["salary"])), 2) : 0m },
                    { "activeTicketsAssigned", rows.Sum(x => Convert.ToInt32(x["activeTickets"])) }
                }
            };
        }

        private static string BuildCsv(ReportResultDto report)
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", report.Columns.Select(EscapeCsv)));
            foreach (var row in report.Rows)
            {
                sb.AppendLine(string.Join(",", report.Columns.Select(col =>
                {
                    object val;
                    row.TryGetValue(col, out val);
                    return EscapeCsv(val == null ? string.Empty : Convert.ToString(val, CultureInfo.InvariantCulture));
                })));
            }
            return sb.ToString();
        }

        private static string EscapeCsv(string value)
        {
            if (value == null) return string.Empty;
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }
    }
}
