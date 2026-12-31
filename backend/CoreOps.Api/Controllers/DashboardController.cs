using System;
using System.Collections.Generic;
using System.Web.Http;
using CoreOps.Api.Infrastructure;
using CoreOps.Api.Models;

namespace CoreOps.Api.Controllers
{
    [RoutePrefix("api")]
    public class DashboardController : ApiController
    {
        [HttpGet, Route("health"), AllowAnonymous]
        public IHttpActionResult Health()
        {
            var dbOk = false;
            string dbError = null;
            try
            {
                DbHelper.ExecuteScalar("SELECT 1");
                dbOk = true;
            }
            catch (Exception ex)
            {
                dbError = ex.Message;
            }

            return Ok(new
            {
                app = "Webosphere",
                framework = ".NET Framework 4.8",
                database = dbOk ? "Connected" : "Unavailable",
                dbError,
                timestampUtc = DateTime.UtcNow
            });
        }

        [HttpGet, Route("dashboard/summary"), JwtAuth]
        public IHttpActionResult Summary()
        {
            var kpis = DbHelper.QuerySingle(
                @"SELECT
                    (SELECT COUNT(1) FROM dbo.users) AS total_users,
                    (SELECT COUNT(1) FROM dbo.user_sessions WHERE is_active = 1 AND expires_at > SYSUTCDATETIME()) AS active_sessions,
                    (SELECT COUNT(1) FROM dbo.departments) AS total_departments,
                    (SELECT COUNT(1) FROM dbo.employees) AS total_employees,
                    (SELECT COUNT(1) FROM dbo.products) AS total_products,
                    (SELECT COUNT(1) FROM dbo.products WHERE stock_qty <= reorder_level OR status = 'Low Stock' OR status = 'Out of Stock') AS low_stock_products,
                    (SELECT ISNULL(SUM(unit_price * stock_qty), 0) FROM dbo.products) AS inventory_value,
                    (SELECT COUNT(1) FROM dbo.customers) AS total_customers,
                    (SELECT COUNT(1) FROM dbo.orders) AS total_orders,
                    (SELECT COUNT(1) FROM dbo.orders WHERE status IN ('New', 'Processing', 'Shipped')) AS pipeline_orders,
                    (SELECT ISNULL(SUM(total_amount), 0) FROM dbo.orders WHERE status <> 'Cancelled') AS total_revenue,
                    (SELECT COUNT(1) FROM dbo.invoices) AS total_invoices,
                    (SELECT ISNULL(SUM(amount), 0) FROM dbo.invoices WHERE status = 'Paid') AS paid_invoice_total,
                    (SELECT ISNULL(SUM(amount), 0) FROM dbo.invoices WHERE status IN ('Unpaid', 'Partial', 'Overdue')) AS outstanding_invoice_total,
                    (SELECT COUNT(1) FROM dbo.invoices WHERE status = 'Overdue') AS overdue_invoices,
                    (SELECT COUNT(1) FROM dbo.tickets WHERE status IN ('Open', 'In Progress')) AS open_tickets,
                    (SELECT COUNT(1) FROM dbo.tickets WHERE priority = 'High' AND status IN ('Open', 'In Progress')) AS high_priority_tickets,
                    (SELECT COUNT(1) FROM dbo.documents) AS total_documents,
                    (SELECT COUNT(1) FROM dbo.integration_logs) AS total_integration_calls",
                r => new DashboardKpisDto
                {
                    TotalUsers = DbHelper.GetInt(r, "total_users"),
                    ActiveSessions = DbHelper.GetInt(r, "active_sessions"),
                    TotalDepartments = DbHelper.GetInt(r, "total_departments"),
                    TotalEmployees = DbHelper.GetInt(r, "total_employees"),
                    TotalProducts = DbHelper.GetInt(r, "total_products"),
                    LowStockProducts = DbHelper.GetInt(r, "low_stock_products"),
                    InventoryValue = DbHelper.GetDecimal(r, "inventory_value"),
                    TotalCustomers = DbHelper.GetInt(r, "total_customers"),
                    TotalOrders = DbHelper.GetInt(r, "total_orders"),
                    PipelineOrders = DbHelper.GetInt(r, "pipeline_orders"),
                    TotalRevenue = DbHelper.GetDecimal(r, "total_revenue"),
                    TotalInvoices = DbHelper.GetInt(r, "total_invoices"),
                    PaidInvoiceTotal = DbHelper.GetDecimal(r, "paid_invoice_total"),
                    OutstandingInvoiceTotal = DbHelper.GetDecimal(r, "outstanding_invoice_total"),
                    OverdueInvoices = DbHelper.GetInt(r, "overdue_invoices"),
                    OpenTickets = DbHelper.GetInt(r, "open_tickets"),
                    HighPriorityTickets = DbHelper.GetInt(r, "high_priority_tickets"),
                    TotalDocuments = DbHelper.GetInt(r, "total_documents"),
                    TotalIntegrationCalls = DbHelper.GetInt(r, "total_integration_calls")
                });

            var ordersByStatus = DbHelper.Query(
                @"SELECT status AS label, COUNT(1) AS cnt, ISNULL(SUM(total_amount), 0) AS amt
                  FROM dbo.orders
                  GROUP BY status
                  ORDER BY amt DESC",
                r => new ChartPointDto
                {
                    Label = DbHelper.GetString(r, "label"),
                    Count = DbHelper.GetInt(r, "cnt"),
                    Amount = DbHelper.GetDecimal(r, "amt")
                });

            var invoicesByStatus = DbHelper.Query(
                @"SELECT status AS label, COUNT(1) AS cnt, ISNULL(SUM(amount), 0) AS amt
                  FROM dbo.invoices
                  GROUP BY status
                  ORDER BY amt DESC",
                r => new ChartPointDto
                {
                    Label = DbHelper.GetString(r, "label"),
                    Count = DbHelper.GetInt(r, "cnt"),
                    Amount = DbHelper.GetDecimal(r, "amt")
                });

            var ticketsByPriority = DbHelper.Query(
                @"SELECT priority AS label, COUNT(1) AS cnt, CAST(0 AS DECIMAL(14,2)) AS amt
                  FROM dbo.tickets
                  GROUP BY priority
                  ORDER BY cnt DESC",
                r => new ChartPointDto
                {
                    Label = DbHelper.GetString(r, "label"),
                    Count = DbHelper.GetInt(r, "cnt"),
                    Amount = DbHelper.GetDecimal(r, "amt")
                });

            var deptBudgets = DbHelper.Query(
                @"SELECT d.code, d.name, d.budget,
                         COUNT(e.id) AS emp_count,
                         ISNULL(SUM(e.salary), 0) AS payroll_total
                  FROM dbo.departments d
                  LEFT JOIN dbo.employees e ON e.department_id = d.id AND e.status = 'Active'
                  GROUP BY d.id, d.code, d.name, d.budget
                  ORDER BY d.budget DESC",
                r => new DepartmentBudgetDto
                {
                    DepartmentCode = DbHelper.GetString(r, "code"),
                    DepartmentName = DbHelper.GetString(r, "name"),
                    Budget = DbHelper.GetDecimal(r, "budget"),
                    EmployeeCount = DbHelper.GetInt(r, "emp_count"),
                    PayrollTotal = DbHelper.GetDecimal(r, "payroll_total")
                });

            var monthlySales = DbHelper.Query(
                @"SELECT FORMAT(order_date, 'yyyy-MM') AS ym,
                         COUNT(1) AS order_count,
                         ISNULL(SUM(total_amount), 0) AS total_amount
                  FROM dbo.orders
                  WHERE status <> 'Cancelled'
                  GROUP BY FORMAT(order_date, 'yyyy-MM')
                  ORDER BY ym ASC",
                r => new MonthlySalesDto
                {
                    Month = DbHelper.GetString(r, "ym"),
                    OrderCount = DbHelper.GetInt(r, "order_count"),
                    TotalAmount = DbHelper.GetDecimal(r, "total_amount")
                });

            var topCustomers = DbHelper.Query(
                @"SELECT TOP 5 c.id, c.full_name, c.company, c.segment,
                         COUNT(o.id) AS order_count,
                         ISNULL(SUM(o.total_amount), 0) AS total_spent
                  FROM dbo.customers c
                  LEFT JOIN dbo.orders o ON o.customer_id = c.id AND o.status <> 'Cancelled'
                  GROUP BY c.id, c.full_name, c.company, c.segment
                  ORDER BY total_spent DESC",
                r => new TopCustomerDto
                {
                    CustomerId = DbHelper.GetInt(r, "id"),
                    CustomerName = DbHelper.GetString(r, "full_name"),
                    Company = DbHelper.GetString(r, "company"),
                    Segment = DbHelper.GetString(r, "segment"),
                    OrderCount = DbHelper.GetInt(r, "order_count"),
                    TotalSpent = DbHelper.GetDecimal(r, "total_spent")
                });

            var recentActivity = DbHelper.Query(
                @"SELECT TOP 12 * FROM (
                    SELECT 'Order' AS type, o.order_number AS ref_code, c.full_name AS title, o.status, o.total_amount AS amount, o.created_at
                    FROM dbo.orders o LEFT JOIN dbo.customers c ON c.id = o.customer_id
                    UNION ALL
                    SELECT 'Invoice' AS type, i.invoice_number AS ref_code, c.full_name AS title, i.status, i.amount, i.created_at
                    FROM dbo.invoices i LEFT JOIN dbo.customers c ON c.id = i.customer_id
                    UNION ALL
                    SELECT 'Ticket' AS type, t.ticket_code AS ref_code, t.subject AS title, t.status, NULL AS amount, t.created_at
                    FROM dbo.tickets t
                    UNION ALL
                    SELECT 'Document' AS type, d.category AS ref_code, d.original_name AS title, 'Uploaded' AS status, NULL AS amount, d.created_at
                    FROM dbo.documents d
                  ) activity
                  ORDER BY created_at DESC",
                r =>
                {
                    var amtOrdinal = r.GetOrdinal("amount");
                    return new RecentActivityDto
                    {
                        Type = DbHelper.GetString(r, "type"),
                        Reference = DbHelper.GetString(r, "ref_code"),
                        Title = DbHelper.GetString(r, "title"),
                        Status = DbHelper.GetString(r, "status"),
                        Amount = r.IsDBNull(amtOrdinal) ? (decimal?)null : Convert.ToDecimal(r.GetValue(amtOrdinal)),
                        CreatedAt = DbHelper.GetDateTime(r, "created_at")
                    };
                });

            return Ok(new DashboardSummaryDto
            {
                Kpis = kpis ?? new DashboardKpisDto(),
                OrdersByStatus = ordersByStatus,
                InvoicesByStatus = invoicesByStatus,
                TicketsByPriority = ticketsByPriority,
                DepartmentBudgets = deptBudgets,
                MonthlySales = monthlySales,
                TopCustomers = topCustomers,
                RecentActivity = recentActivity,
                GeneratedAt = DateTime.UtcNow
            });
        }
    }
}
