using DS.Application.Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Serilog;
using System.Net;
using System.Text.Json;

namespace DS.WebApi.Middleware
{
    /// <summary>
    /// Yagona xato formati:
    /// { "status": 400, "error": "Xabar", "errors": { "phoneNumber": ["..."] } }   (errors — faqat validatsiyada)
    /// </summary>
    public class CustomExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IHostEnvironment _env;

        public CustomExceptionHandlerMiddleware(RequestDelegate next, IHostEnvironment env)
        {
            _next = next;
            _env = env;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex) when (!context.Response.HasStarted)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var code = HttpStatusCode.InternalServerError;
            var message = ex.Message;
            Dictionary<string, string[]>? errors = null;

            switch (ex)
            {
                case FluentValidation.ValidationException validation:
                    code = HttpStatusCode.BadRequest;
                    errors = validation.Errors
                        .GroupBy(e => ErrorResponse.CamelCase(e.PropertyName))
                        .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());
                    message = validation.Errors.FirstOrDefault()?.ErrorMessage ?? "Ma'lumotlar noto'g'ri";
                    break;
                case BadRequestException:
                case FileContentException:
                    code = HttpStatusCode.BadRequest;
                    break;
                case CredentialException:
                    code = HttpStatusCode.Unauthorized;
                    break;
                case ForbiddenException:
                    code = HttpStatusCode.Forbidden;
                    break;
                case NotFoundException:
                    code = HttpStatusCode.NotFound;
                    break;
                case ConflictException:
                    code = HttpStatusCode.Conflict;
                    break;
                case DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } }:
                    code = HttpStatusCode.Conflict;
                    message = "Bunday yozuv allaqachon bor";
                    break;
                case OperationCanceledException when context.RequestAborted.IsCancellationRequested:
                    code = (HttpStatusCode)499;
                    message = "So'rov bekor qilindi";
                    break;
                default:
                    Log.Error(ex, "Kutilmagan xato: {Path}", context.Request.Path);
                    message = _env.IsDevelopment() ? ex.Message : "Serverda kutilmagan xato";
                    break;
            }

            return ErrorResponse.WriteAsync(context, (int)code, message, errors);
        }
    }

    public static class ErrorResponse
    {
        private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
        {
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        };

        public static Task WriteAsync(HttpContext context, int status, string message, Dictionary<string, string[]>? errors = null)
        {
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/json; charset=utf-8";
            object body = errors == null
                ? new { status, error = message }
                : new { status, error = message, errors };
            return context.Response.WriteAsync(JsonSerializer.Serialize(body, Json));
        }

        /// <summary>"Name.uz" -> "name.uz", "Items[0].Price" -> "items[0].price"</summary>
        public static string CamelCase(string name) =>
            string.Join('.', name.Split('.').Select(p => p.Length == 0 ? p : char.ToLowerInvariant(p[0]) + p[1..]));
    }
}
