using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;

namespace CoreOps.Api.Infrastructure
{
    public class ApiExceptionFilter : ExceptionFilterAttribute
    {
        public override void OnException(HttpActionExecutedContext context)
        {
            var ex = context.Exception;
            var status = HttpStatusCode.InternalServerError;
            var message = "An unexpected server error occurred.";

            if (ex is SqlException sqlEx)
            {
                switch (sqlEx.Number)
                {
                    case 2601:
                    case 2627:
                        status = HttpStatusCode.Conflict;
                        message = "A record with the same unique value already exists.";
                        break;
                    case 547:
                        status = HttpStatusCode.Conflict;
                        message = "Cannot complete this operation because the record is referenced by other records, or a selected reference value does not exist.";
                        break;
                    case 2:
                    case 53:
                    case 4060:
                    case 18456:
                        status = HttpStatusCode.ServiceUnavailable;
                        message = "Unable to connect to SQL Server. Verify Web.config connection string and SQL Server status.";
                        break;
                    default:
                        message = $"Database error ({sqlEx.Number}): {sqlEx.Message}";
                        break;
                }
            }
            else if (ex != null)
            {
                message = ex.Message;
            }

            context.Response = context.Request.CreateResponse(status, new { message });
        }
    }
}
