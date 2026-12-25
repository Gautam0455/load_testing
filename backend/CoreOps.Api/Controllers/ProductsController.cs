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
    [JwtAuth, RoutePrefix("api/products")]
    public class ProductsController : ApiController
    {
        private const string SelectSql =
            @"SELECT p.*, c.name AS category_name, s.company_name AS supplier_name
              FROM products p
              LEFT JOIN categories c ON c.id = p.category_id
              LEFT JOIN suppliers s ON s.id = p.supplier_id";

        private static ProductDto Map(IDataRecord r) => new ProductDto
        {
            Id = DbHelper.GetInt(r, "id"),
            Sku = DbHelper.GetString(r, "sku"),
            Name = DbHelper.GetString(r, "name"),
            CategoryId = DbHelper.GetInt(r, "category_id"),
            CategoryName = DbHelper.GetString(r, "category_name"),
            SupplierId = DbHelper.GetInt(r, "supplier_id"),
            SupplierName = DbHelper.GetString(r, "supplier_name"),
            UnitPrice = DbHelper.GetDecimal(r, "unit_price"),
            StockQty = DbHelper.GetInt(r, "stock_qty"),
            ReorderLevel = DbHelper.GetInt(r, "reorder_level"),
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
                where += " AND (p.sku LIKE @search OR p.name LIKE @search OR c.name LIKE @search OR s.company_name LIKE @search)";
                var pattern = "%" + search.Trim() + "%";
                countParams.Add(DbHelper.P("@search", pattern));
                dataParams.Add(DbHelper.P("@search", pattern));
            }
            if (!string.IsNullOrWhiteSpace(status))
            {
                where += " AND p.status = @status";
                countParams.Add(DbHelper.P("@status", status.Trim()));
                dataParams.Add(DbHelper.P("@status", status.Trim()));
            }

            var total = Convert.ToInt32(DbHelper.ExecuteScalar(
                $@"SELECT COUNT(1) FROM products p
                   LEFT JOIN categories c ON c.id = p.category_id
                   LEFT JOIN suppliers s ON s.id = p.supplier_id {where}",
                countParams.ToArray()));
            dataParams.Add(DbHelper.P("@limit", pageSize));
            dataParams.Add(DbHelper.P("@offset", offset));

            var items = DbHelper.Query(
                $"{SelectSql} {where} ORDER BY p.id DESC OFFSET @offset ROWS FETCH NEXT @limit ROWS ONLY",
                Map, dataParams.ToArray());

            var totalAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM products"));
            var activeAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM products WHERE status = 'Active'"));
            var lowStock = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM products WHERE stock_qty <= reorder_level OR status = 'Low Stock'"));

            return Ok(new PagedResult<ProductDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                Stats = new Dictionary<string, int>
                {
                    { "total", totalAll },
                    { "active", activeAll },
                    { "highlight", lowStock }
                }
            });
        }

        [HttpGet, Route("lookup")]
        public IHttpActionResult Lookup()
        {
            var items = DbHelper.Query(
                "SELECT id, name, sku FROM products ORDER BY name",
                r => new LookupItem
                {
                    Id = DbHelper.GetInt(r, "id"),
                    Label = DbHelper.GetString(r, "name"),
                    Extra = DbHelper.GetString(r, "sku")
                });
            return Ok(items);
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            var item = DbHelper.QuerySingle($"{SelectSql} WHERE p.id = @id", Map, DbHelper.P("@id", id));
            return item == null ? (IHttpActionResult)NotFound() : Ok(item);
        }

        [HttpPost, Route("")]
        public IHttpActionResult Create(ProductWriteRequest req)
        {
            if (req == null || !ModelState.IsValid) return BadRequest(ModelState);

            var id = DbHelper.ExecuteInsert(
                @"INSERT INTO products (sku, name, category_id, supplier_id, unit_price, stock_qty, reorder_level, status, description)
                  VALUES (@sku, @name, @catId, @supId, @price, @stock, @reorder, @status, @description)",
                DbHelper.P("@sku", req.Sku.Trim().ToUpperInvariant()),
                DbHelper.P("@name", req.Name.Trim()),
                DbHelper.P("@catId", req.CategoryId),
                DbHelper.P("@supId", req.SupplierId),
                DbHelper.P("@price", req.UnitPrice),
                DbHelper.P("@stock", req.StockQty),
                DbHelper.P("@reorder", req.ReorderLevel),
                DbHelper.P("@status", req.Status.Trim()),
                DbHelper.P("@description", req.Description?.Trim()));

            return Created($"api/products/{id}", DbHelper.QuerySingle($"{SelectSql} WHERE p.id = @id", Map, DbHelper.P("@id", id)));
        }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, ProductWriteRequest req)
        {
            if (req == null || !ModelState.IsValid) return BadRequest(ModelState);

            var affected = DbHelper.ExecuteNonQuery(
                @"UPDATE products SET sku=@sku, name=@name, category_id=@catId, supplier_id=@supId,
                  unit_price=@price, stock_qty=@stock, reorder_level=@reorder, status=@status, description=@description
                  WHERE id=@id",
                DbHelper.P("@id", id),
                DbHelper.P("@sku", req.Sku.Trim().ToUpperInvariant()),
                DbHelper.P("@name", req.Name.Trim()),
                DbHelper.P("@catId", req.CategoryId),
                DbHelper.P("@supId", req.SupplierId),
                DbHelper.P("@price", req.UnitPrice),
                DbHelper.P("@stock", req.StockQty),
                DbHelper.P("@reorder", req.ReorderLevel),
                DbHelper.P("@status", req.Status.Trim()),
                DbHelper.P("@description", req.Description?.Trim()));

            if (affected == 0) return NotFound();
            return GetById(id);
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            var affected = DbHelper.ExecuteNonQuery("DELETE FROM products WHERE id = @id", DbHelper.P("@id", id));
            if (affected == 0) return NotFound();
            return Content(HttpStatusCode.OK, ApiMessage.Ok("Product deleted successfully."));
        }
    }
}
