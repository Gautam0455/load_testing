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
    [JwtAuth, RoutePrefix("api/employees")]
    public class EmployeesController : ApiController
    {
        private const string SelectSql =
            @"SELECT e.*, d.name AS department_name
              FROM employees e
              LEFT JOIN departments d ON d.id = e.department_id";

        private static EmployeeDto Map(IDataRecord r) => new EmployeeDto
        {
            Id = DbHelper.GetInt(r, "id"),
            EmployeeCode = DbHelper.GetString(r, "employee_code"),
            FullName = DbHelper.GetString(r, "full_name"),
            Email = DbHelper.GetString(r, "email"),
            Phone = DbHelper.GetString(r, "phone"),
            DepartmentId = DbHelper.GetInt(r, "department_id"),
            DepartmentName = DbHelper.GetString(r, "department_name"),
            Designation = DbHelper.GetString(r, "designation"),
            Salary = DbHelper.GetDecimal(r, "salary"),
            HireDate = DbHelper.GetDateString(r, "hire_date"),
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
                where += " AND (e.employee_code LIKE @search OR e.full_name LIKE @search OR e.email LIKE @search OR e.designation LIKE @search OR d.name LIKE @search)";
                var pattern = "%" + search.Trim() + "%";
                countParams.Add(DbHelper.P("@search", pattern));
                dataParams.Add(DbHelper.P("@search", pattern));
            }
            if (!string.IsNullOrWhiteSpace(status))
            {
                where += " AND e.status = @status";
                countParams.Add(DbHelper.P("@status", status.Trim()));
                dataParams.Add(DbHelper.P("@status", status.Trim()));
            }

            var total = Convert.ToInt32(DbHelper.ExecuteScalar(
                $"SELECT COUNT(1) FROM employees e LEFT JOIN departments d ON d.id = e.department_id {where}",
                countParams.ToArray()));
            dataParams.Add(DbHelper.P("@limit", pageSize));
            dataParams.Add(DbHelper.P("@offset", offset));

            var items = DbHelper.Query(
                $"{SelectSql} {where} ORDER BY e.id DESC OFFSET @offset ROWS FETCH NEXT @limit ROWS ONLY",
                Map, dataParams.ToArray());

            var totalAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM employees"));
            var activeAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM employees WHERE status = 'Active'"));
            var onLeave = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM employees WHERE status = 'On Leave'"));

            return Ok(new PagedResult<EmployeeDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                Stats = new Dictionary<string, int>
                {
                    { "total", totalAll },
                    { "active", activeAll },
                    { "highlight", onLeave }
                }
            });
        }

        [HttpGet, Route("lookup")]
        public IHttpActionResult Lookup()
        {
            var items = DbHelper.Query(
                "SELECT id, full_name, employee_code FROM employees ORDER BY full_name",
                r => new LookupItem
                {
                    Id = DbHelper.GetInt(r, "id"),
                    Label = DbHelper.GetString(r, "full_name"),
                    Extra = DbHelper.GetString(r, "employee_code")
                });
            return Ok(items);
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            var item = DbHelper.QuerySingle($"{SelectSql} WHERE e.id = @id", Map, DbHelper.P("@id", id));
            return item == null ? (IHttpActionResult)NotFound() : Ok(item);
        }

        [HttpPost, Route("")]
        public IHttpActionResult Create(EmployeeWriteRequest req)
        {
            if (req == null || !ModelState.IsValid) return BadRequest(ModelState);
            if (!DateTime.TryParse(req.HireDate, out var hireDate)) return BadRequest("Invalid hire date.");

            var id = DbHelper.ExecuteInsert(
                @"INSERT INTO employees (employee_code, full_name, email, phone, department_id, designation, salary, hire_date, status)
                  VALUES (@code, @fullName, @email, @phone, @deptId, @designation, @salary, @hireDate, @status)",
                DbHelper.P("@code", req.EmployeeCode.Trim().ToUpperInvariant()),
                DbHelper.P("@fullName", req.FullName.Trim()),
                DbHelper.P("@email", req.Email.Trim().ToLowerInvariant()),
                DbHelper.P("@phone", req.Phone?.Trim()),
                DbHelper.P("@deptId", req.DepartmentId),
                DbHelper.P("@designation", req.Designation.Trim()),
                DbHelper.P("@salary", req.Salary),
                DbHelper.P("@hireDate", hireDate.ToString("yyyy-MM-dd")),
                DbHelper.P("@status", req.Status.Trim()));

            return Created($"api/employees/{id}", DbHelper.QuerySingle($"{SelectSql} WHERE e.id = @id", Map, DbHelper.P("@id", id)));
        }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, EmployeeWriteRequest req)
        {
            if (req == null || !ModelState.IsValid) return BadRequest(ModelState);
            if (!DateTime.TryParse(req.HireDate, out var hireDate)) return BadRequest("Invalid hire date.");

            var affected = DbHelper.ExecuteNonQuery(
                @"UPDATE employees SET employee_code=@code, full_name=@fullName, email=@email, phone=@phone,
                  department_id=@deptId, designation=@designation, salary=@salary, hire_date=@hireDate, status=@status
                  WHERE id=@id",
                DbHelper.P("@id", id),
                DbHelper.P("@code", req.EmployeeCode.Trim().ToUpperInvariant()),
                DbHelper.P("@fullName", req.FullName.Trim()),
                DbHelper.P("@email", req.Email.Trim().ToLowerInvariant()),
                DbHelper.P("@phone", req.Phone?.Trim()),
                DbHelper.P("@deptId", req.DepartmentId),
                DbHelper.P("@designation", req.Designation.Trim()),
                DbHelper.P("@salary", req.Salary),
                DbHelper.P("@hireDate", hireDate.ToString("yyyy-MM-dd")),
                DbHelper.P("@status", req.Status.Trim()));

            if (affected == 0) return NotFound();
            return GetById(id);
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            var affected = DbHelper.ExecuteNonQuery("DELETE FROM employees WHERE id = @id", DbHelper.P("@id", id));
            if (affected == 0) return NotFound();
            return Content(HttpStatusCode.OK, ApiMessage.Ok("Employee deleted successfully."));
        }
    }
}
