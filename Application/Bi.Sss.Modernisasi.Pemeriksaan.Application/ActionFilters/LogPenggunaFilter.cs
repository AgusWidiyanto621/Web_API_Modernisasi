using Bi.Sss.Modernisasi.Library.Helpers.Masking;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Administration.Request.Autentikasi;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.ActionFilters
{
    public class LogPenggunaFilter : IAsyncActionFilter
    {
        private readonly ILogger<LogPenggunaFilter> _logger;
        private readonly ILogPenggunaService _logPenggunaService;        

        public LogPenggunaFilter(ILogger<LogPenggunaFilter> logger
            , ILogPenggunaService logPenggunaService)
        {
            _logger = logger;
            _logPenggunaService = logPenggunaService;            
        }

        public async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next)
        {
            var httpContext = context.HttpContext;

            var request = httpContext.Request;
            var response = httpContext.Response;

            // Allow request body to be read multiple times
            request.EnableBuffering();

            string requestBody = string.Empty;
            string responseBody = string.Empty;

            // Read request body
            if (request.ContentLength > 0)
            {
                request.Body.Position = 0;

                using var reader = new StreamReader(
                    request.Body,
                    Encoding.UTF8,
                    detectEncodingFromByteOrderMarks: false,
                    leaveOpen: true);

                requestBody = MaskSensitivePayload(await reader.ReadToEndAsync());

                // Reset stream position
                request.Body.Position = 0;
            }

            var originalBodyStream = response.Body;
            using var memoryStream = new MemoryStream();
            response.Body = memoryStream;

            var ip = httpContext.Connection.RemoteIpAddress?.ToString();

            var user = httpContext.User;

            var userIdString =
                user?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user?.FindFirst("sub")?.Value;

            Guid? userId = null;

            if (Guid.TryParse(userIdString, out var parsedUserId))
            {
                userId = parsedUserId;
            }

            var email =
                user?.FindFirst(ClaimTypes.Email)?.Value
                ?? user?.FindFirst("email")?.Value
                ?? "";

            var username =
                user?.FindFirst(ClaimTypes.Name)?.Value
                ?? user?.FindFirst("preferred_username")?.Value
                ?? user?.Identity?.Name
                ?? "";

            if (string.IsNullOrWhiteSpace(username))
            {
                username = ExtractUsernameFromArguments(context.ActionArguments) ?? string.Empty;
            }

            var controller =
                context.RouteData.Values["controller"]?.ToString();

            var action =
                context.RouteData.Values["action"]?.ToString();

            // masking password prevent audit log, plain text password.
            if (string.Equals(controller, "Autentikasi", StringComparison.OrdinalIgnoreCase) && string.Equals(action, "Login", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(requestBody))
            {
                var loginRequest = JsonSerializer.Deserialize<LoginRequest>(requestBody);
                if (loginRequest != null && !string.IsNullOrWhiteSpace(loginRequest.Password))
                {
                    loginRequest.Password = MaskString(loginRequest.Password);
                    requestBody = JsonSerializer.Serialize(loginRequest);
                }
            }

            ActionExecutedContext executedContext;

            try
            {
                executedContext = await next();

                if (executedContext.Result is ObjectResult objectResult)
                {
                    //var value = objectResult.Value;
                    responseBody = MaskSensitivePayload(JsonSerializer.Serialize(objectResult.Value));
                }

                if (executedContext.Result is JsonResult jsonResult)
                {
                    //var value = jsonResult.Value;
                    responseBody = MaskSensitivePayload(JsonSerializer.Serialize(jsonResult.Value));
                }

                if (executedContext.Result is ContentResult contentResult)
                {
                    //var value = contentResult.Content;
                    responseBody = MaskSensitivePayload(contentResult.Content!);
                }
            }
            catch (Exception ex)
            {
                var errorLogTimeUtc = DateTime.UtcNow;
                var errorLog = new LogPenggunaEntity
                {
                    Id = Guid.NewGuid(),
                    IdPengguna = userId,
                    Username = username,
                    Email = email,
                    Host = ip,
                    IpAddress = ip,
                    Method = request.Method,
                    Controller = controller,
                    Action = action,
                    StatusCode = 500,
                    NewData = requestBody, // as request body
                    OldData = responseBody, // as response body
                    DetailAktifitas = BuildDetailAktifitas(username, controller, action, request, true, errorLogTimeUtc),
                    RequestId = httpContext.TraceIdentifier,
                    CreatedDate = errorLogTimeUtc
                };

                await _logPenggunaService.Create(errorLog);

                _logger.LogError(ex,
                    "Unhandled exception on {Controller}/{Action}",
                    controller,
                    action);

                throw;
            }
            finally
            {
                httpContext.Response.Body = originalBodyStream;
            }

            var logTimeUtc = DateTime.UtcNow;
            var logPengguna = new LogPenggunaEntity
            {
                Id = Guid.NewGuid(),
                IdPengguna = userId,
                Username = username,
                Email = email,
                Host = ip,
                IpAddress = ip,
                Method = request.Method,
                Controller = controller,
                Action = action,
                NewData = requestBody, // as request body
                OldData = responseBody, // as response body
                DetailAktifitas = BuildDetailAktifitas(username, controller, action, request, false, logTimeUtc),
                RequestId = httpContext.TraceIdentifier,
                StatusCode = httpContext.Response.StatusCode,
                CreatedDate = logTimeUtc
            };

            await _logPenggunaService.Create(logPengguna);
        }

        private static string BuildDetailAktifitas(
            string username,
            string? controller,
            string? action,
            HttpRequest request,
            bool isError,
            DateTime logTimeUtc)
        {
            var safeUsername = string.IsNullOrWhiteSpace(username) ? "User" : username;
            var menu = ToDisplayName(controller);
            var activity = ToActivityDescription(action, request, logTimeUtc);
            var suffix = isError ? " (gagal)" : string.Empty;

            return $"User {safeUsername} {activity} pada {menu}{suffix}";
        }

        private static string ToActivityDescription(string? action, HttpRequest request, DateTime logTimeUtc)
        {
            var normalized = (action ?? string.Empty).Replace("Async", string.Empty, StringComparison.OrdinalIgnoreCase);
            var requestHint = $"{request.Path} {request.QueryString}";
            var combined = $"{normalized} {requestHint}";

            if (ContainsAny(combined, "Login"))
                return $"Login pada {ToJakartaTimeText(logTimeUtc)}";
            if (ContainsAny(combined, "Logout"))
                return "Logout";
            if (ContainsAny(combined, "Export", "Download", "Cetak", "Pdf", "PDF", "Excel", "Xlsx", "Xls"))
                return $"Export File {ToExportFileType(combined)}";
            if (ContainsAny(combined, "Create", "Add", "Tambah"))
                return "Menambahkan data record baru";
            if (ContainsAny(combined, "Update", "Edit", "Ubah"))
                return "Melakukan perubahan atau editing";
            if (ContainsAny(combined, "Delete", "Remove", "Hapus"))
                return "Menghapus data record";
            if (ContainsAny(combined, "GetById", "Detail", "View", "Lihat"))
                return "Melihat detail";
            if (ContainsAny(combined, "Get", "Search", "List", "Index", "DropDown", "Dropdown"))
                return "Melihat daftar";

            return "Mengakses";
        }

        private static string ToExportFileType(string value)
        {
            if (ContainsAny(value, "Pdf", "PDF"))
                return "PDF";
            if (ContainsAny(value, "Excel", "Xlsx", "Xls"))
                return "Excel";

            return "File";
        }

        private static string ToJakartaTimeText(DateTime utcDateTime)
        {
            var utc = utcDateTime.Kind == DateTimeKind.Utc
                ? utcDateTime
                : DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);

            var timeZoneId = OperatingSystem.IsWindows()
                ? "SE Asia Standard Time"
                : "Asia/Jakarta";

            var jakartaTime = TimeZoneInfo.ConvertTimeFromUtc(utc, TimeZoneInfo.FindSystemTimeZoneById(timeZoneId));

            return $"{jakartaTime:dd/MM/yyyy HH:mm:ss} WIB";
        }

        private static string ToDisplayName(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "menu";

            var name = value.EndsWith("Controller", StringComparison.OrdinalIgnoreCase)
                ? value[..^"Controller".Length]
                : value;

            return string.Concat(name.Select((character, index) =>
                index > 0 && char.IsUpper(character) ? $" {character}" : character.ToString()));
        }

        private static bool ContainsAny(string value, params string[] keywords)
        {
            return keywords.Any(keyword => value.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        private static string? ExtractUsernameFromArguments(IDictionary<string, object?> arguments)
        {
            if (arguments == null || arguments.Count == 0)
            {
                return null;
            }

            foreach (var argument in arguments.Values)
            {
                if (argument is null)
                {
                    continue;
                }

                var property = argument.GetType().GetProperty("Username")
                    ?? argument.GetType().GetProperty("UserName")
                    ?? argument.GetType().GetProperty("Email");

                var value = property?.GetValue(argument)?.ToString();

                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
            }

            return null;
        }

        private static string MaskSensitivePayload(string value)
        {
            return SensitiveDataMasker.MaskPayload(value) ?? value;
        }

        private string MaskString(string value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            return new string('*', value.Length);
        }
    }
}