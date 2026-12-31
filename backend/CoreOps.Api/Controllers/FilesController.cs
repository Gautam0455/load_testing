using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Hosting;
using System.Web.Http;
using CoreOps.Api.Infrastructure;
using CoreOps.Api.Models;

namespace CoreOps.Api.Controllers
{
    [JwtAuth, RoutePrefix("api/files")]
    public class FilesController : ApiController
    {
        private static readonly HashSet<string> AllowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf", ".txt", ".csv", ".json", ".xml",
            ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx",
            ".png", ".jpg", ".jpeg", ".gif", ".svg", ".webp",
            ".zip", ".log"
        };

        private const string SelectSql =
            @"SELECT d.id, d.original_name, d.stored_name, d.content_type, d.file_size,
                     d.category, d.entity_type, d.entity_id, d.description,
                     d.uploaded_by, u.full_name AS uploaded_by_name, d.created_at
              FROM dbo.documents d
              LEFT JOIN dbo.users u ON u.id = d.uploaded_by";

        private static string GetUploadFolder()
        {
            var configured = ConfigurationManager.AppSettings["UploadDirectory"] ?? "~/App_Data/Uploads";
            var physical = HostingEnvironment.MapPath(configured)
                ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "Uploads");
            if (!Directory.Exists(physical))
                Directory.CreateDirectory(physical);
            return physical;
        }

        private static long GetMaxUploadSizeBytes()
        {
            return long.TryParse(ConfigurationManager.AppSettings["MaxUploadSizeBytes"], out var max) && max > 0
                ? max
                : 10L * 1024L * 1024L;
        }

        private static DocumentDto Map(IDataRecord r)
        {
            var sizeOrdinal = r.GetOrdinal("file_size");
            return new DocumentDto
            {
                Id = DbHelper.GetInt(r, "id"),
                OriginalName = DbHelper.GetString(r, "original_name"),
                ContentType = DbHelper.GetString(r, "content_type"),
                FileSize = r.IsDBNull(sizeOrdinal) ? 0L : Convert.ToInt64(r.GetValue(sizeOrdinal)),
                Category = DbHelper.GetString(r, "category"),
                EntityType = DbHelper.GetString(r, "entity_type"),
                EntityId = DbHelper.GetNullableInt(r, "entity_id"),
                Description = DbHelper.GetString(r, "description"),
                UploadedBy = DbHelper.GetNullableInt(r, "uploaded_by"),
                UploadedByName = DbHelper.GetString(r, "uploaded_by_name"),
                CreatedAt = DbHelper.GetDateTime(r, "created_at")
            };
        }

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
                where += " AND (d.original_name LIKE @search OR d.category LIKE @search OR d.description LIKE @search OR d.entity_type LIKE @search)";
                var pattern = "%" + search.Trim() + "%";
                countParams.Add(DbHelper.P("@search", pattern));
                dataParams.Add(DbHelper.P("@search", pattern));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                where += " AND d.category = @category";
                countParams.Add(DbHelper.P("@category", status.Trim()));
                dataParams.Add(DbHelper.P("@category", status.Trim()));
            }

            var total = Convert.ToInt32(DbHelper.ExecuteScalar(
                $"SELECT COUNT(1) FROM dbo.documents d {where}", countParams.ToArray()));
            dataParams.Add(DbHelper.P("@limit", pageSize));
            dataParams.Add(DbHelper.P("@offset", offset));

            var items = DbHelper.Query(
                $"{SelectSql} {where} ORDER BY d.id DESC OFFSET @offset ROWS FETCH NEXT @limit ROWS ONLY",
                Map, dataParams.ToArray());

            var totalAll = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(1) FROM dbo.documents"));
            var totalBytesObj = DbHelper.ExecuteScalar("SELECT ISNULL(SUM(file_size), 0) FROM dbo.documents");
            var totalKb = (int)Math.Round(Convert.ToDouble(totalBytesObj) / 1024.0);
            var distinctCategories = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT COUNT(DISTINCT category) FROM dbo.documents"));

            return Ok(new PagedResult<DocumentDto>
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                Stats = new Dictionary<string, int>
                {
                    { "total", totalAll },
                    { "active", distinctCategories },
                    { "highlight", totalKb }
                }
            });
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            var doc = DbHelper.QuerySingle($"{SelectSql} WHERE d.id = @id", Map, DbHelper.P("@id", id));
            return doc == null ? (IHttpActionResult)NotFound() : Ok(doc);
        }

        [HttpPost, Route("upload")]
        public async Task<IHttpActionResult> Upload()
        {
            if (!Request.Content.IsMimeMultipartContent())
                return Content(HttpStatusCode.UnsupportedMediaType, new { message = "Expected multipart/form-data request." });

            var uploadFolder = GetUploadFolder();
            var tempFolder = Path.Combine(uploadFolder, "_temp");
            if (!Directory.Exists(tempFolder)) Directory.CreateDirectory(tempFolder);

            var provider = new MultipartFormDataStreamProvider(tempFolder);
            await Request.Content.ReadAsMultipartAsync(provider);

            var fileData = provider.FileData.FirstOrDefault();
            if (fileData == null)
                return BadRequest("No file was attached to the upload request.");

            try
            {
                var rawName = fileData.Headers.ContentDisposition?.FileName ?? "document.bin";
                rawName = rawName.Trim('\"');
                var originalName = Path.GetFileName(rawName);
                var ext = Path.GetExtension(originalName);

                if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
                {
                    return Content(HttpStatusCode.BadRequest, new
                    {
                        message = $"File type '{ext}' is not allowed. Allowed types: {string.Join(", ", AllowedExtensions.OrderBy(x => x))}"
                    });
                }

                var fileInfo = new FileInfo(fileData.LocalFileName);
                var maxSize = GetMaxUploadSizeBytes();
                if (fileInfo.Length > maxSize)
                {
                    return Content(HttpStatusCode.RequestEntityTooLarge, new
                    {
                        message = $"File exceeds maximum allowed size of {maxSize / (1024 * 1024)} MB."
                    });
                }

                var storedName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
                var destPath = Path.Combine(uploadFolder, storedName);
                File.Move(fileData.LocalFileName, destPath);

                var category = provider.FormData["category"];
                if (string.IsNullOrWhiteSpace(category)) category = "General";

                var entityType = provider.FormData["entityType"];
                int? entityId = int.TryParse(provider.FormData["entityId"], out var parsedEid) && parsedEid > 0 ? parsedEid : (int?)null;
                var description = provider.FormData["description"];

                var contentType = fileData.Headers.ContentType?.MediaType;
                if (string.IsNullOrWhiteSpace(contentType))
                    contentType = MimeMapping.GetMimeMapping(originalName);

                var principal = User as ClaimsPrincipal;
                var userIdStr = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                int? uploadedBy = int.TryParse(userIdStr, out var uid) ? uid : (int?)null;

                var id = DbHelper.ExecuteInsert(
                    @"INSERT INTO dbo.documents (original_name, stored_name, content_type, file_size, category, entity_type, entity_id, description, uploaded_by)
                      VALUES (@originalName, @storedName, @contentType, @fileSize, @category, @entityType, @entityId, @description, @uploadedBy)",
                    DbHelper.P("@originalName", originalName),
                    DbHelper.P("@storedName", storedName),
                    DbHelper.P("@contentType", contentType),
                    DbHelper.P("@fileSize", fileInfo.Length),
                    DbHelper.P("@category", category.Trim()),
                    DbHelper.P("@entityType", string.IsNullOrWhiteSpace(entityType) ? null : entityType.Trim()),
                    DbHelper.P("@entityId", entityId),
                    DbHelper.P("@description", string.IsNullOrWhiteSpace(description) ? null : description.Trim()),
                    DbHelper.P("@uploadedBy", uploadedBy));

                var created = DbHelper.QuerySingle($"{SelectSql} WHERE d.id = @id", Map, DbHelper.P("@id", id));
                return Created($"api/files/{id}", created);
            }
            finally
            {
                if (File.Exists(fileData.LocalFileName))
                {
                    try { File.Delete(fileData.LocalFileName); } catch { }
                }
            }
        }

        [HttpGet, Route("{id:int}/download")]
        public HttpResponseMessage Download(int id)
        {
            var row = DbHelper.QuerySingle(
                "SELECT original_name, stored_name, content_type FROM dbo.documents WHERE id = @id",
                r => new
                {
                    OriginalName = DbHelper.GetString(r, "original_name"),
                    StoredName = DbHelper.GetString(r, "stored_name"),
                    ContentType = DbHelper.GetString(r, "content_type")
                },
                DbHelper.P("@id", id));

            if (row == null)
                return Request.CreateResponse(HttpStatusCode.NotFound, new { message = "Document not found." });

            var uploadFolder = Path.GetFullPath(GetUploadFolder());
            var safeFileName = Path.GetFileName(row.StoredName);
            var fullPath = Path.GetFullPath(Path.Combine(uploadFolder, safeFileName));

            if (!fullPath.StartsWith(uploadFolder, StringComparison.OrdinalIgnoreCase) || !File.Exists(fullPath))
                return Request.CreateResponse(HttpStatusCode.NotFound, new { message = "Stored file could not be found on disk." });

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StreamContent(stream)
            };
            response.Content.Headers.ContentType = new MediaTypeHeaderValue(
                string.IsNullOrWhiteSpace(row.ContentType) ? "application/octet-stream" : row.ContentType);
            response.Content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
            {
                FileName = row.OriginalName
            };
            response.Content.Headers.ContentLength = stream.Length;
            return response;
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            var storedName = DbHelper.ExecuteScalar(
                "SELECT stored_name FROM dbo.documents WHERE id = @id",
                DbHelper.P("@id", id)) as string;

            if (storedName == null) return NotFound();

            var affected = DbHelper.ExecuteNonQuery("DELETE FROM dbo.documents WHERE id = @id", DbHelper.P("@id", id));
            if (affected == 0) return NotFound();

            try
            {
                var uploadFolder = Path.GetFullPath(GetUploadFolder());
                var fullPath = Path.GetFullPath(Path.Combine(uploadFolder, Path.GetFileName(storedName)));
                if (fullPath.StartsWith(uploadFolder, StringComparison.OrdinalIgnoreCase) && File.Exists(fullPath))
                    File.Delete(fullPath);
            }
            catch { }

            return Content(HttpStatusCode.OK, ApiMessage.Ok("Document deleted successfully."));
        }
    }
}
