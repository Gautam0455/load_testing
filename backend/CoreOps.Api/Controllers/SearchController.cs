using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using CoreOps.Api.Infrastructure;
using CoreOps.Api.Models;

namespace CoreOps.Api.Controllers
{
    [JwtAuth, RoutePrefix("api/search")]
    public class SearchController : ApiController
    {
        [HttpGet, Route("")]
        public IHttpActionResult Search(string q = null, string module = null, int limit = 5)
        {
            var term = (q ?? string.Empty).Trim();
            limit = Math.Min(25, Math.Max(1, limit));

            if (string.IsNullOrWhiteSpace(term))
            {
                return Ok(new GlobalSearchResponseDto
                {
                    Query = string.Empty,
                    TotalMatches = 0,
                    Groups = new List<SearchGroupDto>()
                });
            }

            var pattern = "%" + term + "%";
            var filterModule = (module ?? string.Empty).Trim().ToLowerInvariant();
            var groups = new List<SearchGroupDto>();

            bool Include(string key) => string.IsNullOrEmpty(filterModule) || filterModule == key;

            if (Include("users"))
            {
                AddGroup(groups, "users", "Users", "/users",
                    DbHelper.Query(
                        $@"SELECT TOP {limit} id, role AS code, full_name AS title, email AS subtitle, status
                           FROM dbo.users
                           WHERE full_name LIKE @p OR email LIKE @p OR role LIKE @p
                           ORDER BY id DESC",
                        MapItem("/users"), DbHelper.P("@p", pattern)));
            }

            if (Include("departments"))
            {
                AddGroup(groups, "departments", "Departments", "/departments",
                    DbHelper.Query(
                        $@"SELECT TOP {limit} id, code, name AS title, ISNULL(head_name, location) AS subtitle, status
                           FROM dbo.departments
                           WHERE code LIKE @p OR name LIKE @p OR head_name LIKE @p OR location LIKE @p
                           ORDER BY id DESC",
                        MapItem("/departments"), DbHelper.P("@p", pattern)));
            }

            if (Include("employees"))
            {
                AddGroup(groups, "employees", "Employees", "/employees",
                    DbHelper.Query(
                        $@"SELECT TOP {limit} id, employee_code AS code, full_name AS title, designation + ' • ' + email AS subtitle, status
                           FROM dbo.employees
                           WHERE employee_code LIKE @p OR full_name LIKE @p OR email LIKE @p OR designation LIKE @p
                           ORDER BY id DESC",
                        MapItem("/employees"), DbHelper.P("@p", pattern)));
            }

            if (Include("categories"))
            {
                AddGroup(groups, "categories", "Categories", "/categories",
                    DbHelper.Query(
                        $@"SELECT TOP {limit} id, code, name AS title, description AS subtitle, status
                           FROM dbo.categories
                           WHERE code LIKE @p OR name LIKE @p OR description LIKE @p
                           ORDER BY id DESC",
                        MapItem("/categories"), DbHelper.P("@p", pattern)));
            }

            if (Include("suppliers"))
            {
                AddGroup(groups, "suppliers", "Suppliers", "/suppliers",
                    DbHelper.Query(
                        $@"SELECT TOP {limit} id, ISNULL(city, 'Vendor') AS code, company_name AS title, contact_person + ' • ' + email AS subtitle, status
                           FROM dbo.suppliers
                           WHERE company_name LIKE @p OR contact_person LIKE @p OR email LIKE @p OR city LIKE @p
                           ORDER BY id DESC",
                        MapItem("/suppliers"), DbHelper.P("@p", pattern)));
            }

            if (Include("products"))
            {
                AddGroup(groups, "products", "Products", "/products",
                    DbHelper.Query(
                        $@"SELECT TOP {limit} p.id, p.sku AS code, p.name AS title, ISNULL(c.name, '') + ' • $' + CAST(p.unit_price AS NVARCHAR(20)) AS subtitle, p.status
                           FROM dbo.products p
                           LEFT JOIN dbo.categories c ON c.id = p.category_id
                           WHERE p.sku LIKE @p OR p.name LIKE @p OR p.description LIKE @p OR c.name LIKE @p
                           ORDER BY p.id DESC",
                        MapItem("/products"), DbHelper.P("@p", pattern)));
            }

            if (Include("customers"))
            {
                AddGroup(groups, "customers", "Customers", "/customers",
                    DbHelper.Query(
                        $@"SELECT TOP {limit} id, segment AS code, full_name AS title, ISNULL(company, email) + ' • ' + ISNULL(city, '') AS subtitle, status
                           FROM dbo.customers
                           WHERE full_name LIKE @p OR company LIKE @p OR email LIKE @p OR city LIKE @p
                           ORDER BY id DESC",
                        MapItem("/customers"), DbHelper.P("@p", pattern)));
            }

            if (Include("orders"))
            {
                AddGroup(groups, "orders", "Orders", "/orders",
                    DbHelper.Query(
                        $@"SELECT TOP {limit} o.id, o.order_number AS code, ISNULL(c.full_name, 'Customer') AS title, '$' + CAST(o.total_amount AS NVARCHAR(20)) + ' • ' + o.payment_status AS subtitle, o.status
                           FROM dbo.orders o
                           LEFT JOIN dbo.customers c ON c.id = o.customer_id
                           WHERE o.order_number LIKE @p OR c.full_name LIKE @p OR o.notes LIKE @p OR o.payment_status LIKE @p
                           ORDER BY o.id DESC",
                        MapItem("/orders"), DbHelper.P("@p", pattern)));
            }

            if (Include("invoices"))
            {
                AddGroup(groups, "invoices", "Invoices", "/invoices",
                    DbHelper.Query(
                        $@"SELECT TOP {limit} i.id, i.invoice_number AS code, ISNULL(c.full_name, 'Customer') AS title, '$' + CAST(i.amount AS NVARCHAR(20)) + ' • Due ' + CONVERT(NVARCHAR(10), i.due_date, 120) AS subtitle, i.status
                           FROM dbo.invoices i
                           LEFT JOIN dbo.customers c ON c.id = i.customer_id
                           WHERE i.invoice_number LIKE @p OR c.full_name LIKE @p OR i.notes LIKE @p
                           ORDER BY i.id DESC",
                        MapItem("/invoices"), DbHelper.P("@p", pattern)));
            }

            if (Include("tickets"))
            {
                AddGroup(groups, "tickets", "Support Tickets", "/tickets",
                    DbHelper.Query(
                        $@"SELECT TOP {limit} t.id, t.ticket_code AS code, t.subject AS title, t.category + ' • ' + t.priority + ' Priority' AS subtitle, t.status
                           FROM dbo.tickets t
                           WHERE t.ticket_code LIKE @p OR t.subject LIKE @p OR t.description LIKE @p OR t.category LIKE @p
                           ORDER BY t.id DESC",
                        MapItem("/tickets"), DbHelper.P("@p", pattern)));
            }

            if (Include("files"))
            {
                AddGroup(groups, "files", "Documents", "/files",
                    DbHelper.Query(
                        $@"SELECT TOP {limit} id, category AS code, original_name AS title, ISNULL(description, content_type) AS subtitle, 'Active' AS status
                           FROM dbo.documents
                           WHERE original_name LIKE @p OR category LIKE @p OR description LIKE @p
                           ORDER BY id DESC",
                        MapItem("/files"), DbHelper.P("@p", pattern)));
            }

            return Ok(new GlobalSearchResponseDto
            {
                Query = term,
                TotalMatches = groups.Sum(g => g.Count),
                Groups = groups
            });
        }

        private static Func<System.Data.IDataRecord, SearchResultItemDto> MapItem(string route)
        {
            return r => new SearchResultItemDto
            {
                Id = DbHelper.GetInt(r, "id"),
                Code = DbHelper.GetString(r, "code"),
                Title = DbHelper.GetString(r, "title"),
                Subtitle = DbHelper.GetString(r, "subtitle"),
                Status = DbHelper.GetString(r, "status"),
                Route = route
            };
        }

        private static void AddGroup(List<SearchGroupDto> groups, string module, string label, string route, List<SearchResultItemDto> items)
        {
            if (items != null && items.Count > 0)
            {
                groups.Add(new SearchGroupDto
                {
                    Module = module,
                    Label = label,
                    Route = route,
                    Count = items.Count,
                    Items = items
                });
            }
        }
    }
}
