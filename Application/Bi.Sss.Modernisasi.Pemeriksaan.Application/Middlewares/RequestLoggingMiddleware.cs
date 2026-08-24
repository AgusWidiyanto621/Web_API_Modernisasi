using Bi.Sss.Modernisasi.Library.Helpers.Masking;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Middlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next,
            IServiceScopeFactory scopeFactory,
            ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            if (context.Request.Path.StartsWithSegments("/health") ||
                context.Request.Path.StartsWithSegments("/swagger") ||
                context.Request.Path.StartsWithSegments("/_framework"))
            {
                await _next(context);
                return;
            }

            context.Request.EnableBuffering();

            var requestBody = SensitiveDataMasker.MaskPayload(await new StreamReader(
                context.Request.Body,
                Encoding.UTF8,
                leaveOpen: true
            ).ReadToEndAsync());

            context.Request.Body.Position = 0;

            var originalBody = context.Response.Body;

            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            await context.Response.Body.FlushAsync();

            responseBody.Position = 0;

            var response = SensitiveDataMasker.MaskPayload(await new StreamReader(responseBody, Encoding.UTF8)
                .ReadToEndAsync());

            responseBody.Position = 0;

            await responseBody.CopyToAsync(originalBody);

            string ip = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();

            if (string.IsNullOrEmpty(ip))
            {
                ip = context.Connection.RemoteIpAddress?.ToString();
            }

            if (ip != null && ip.Contains(","))
            {
                ip = ip.Split(',')[0].Trim();
            }

            var log = new LogAplikasiEntity
            {
                Id = Guid.NewGuid(),
                IpAddress = ip,
                RequestId = Guid.NewGuid().ToString(),
                RequestMessage = requestBody?.Length > 3000
                ? requestBody.Substring(0, 3000)
                : requestBody,

                ResponseMessage = response?.Length > 3000
                ? response.Substring(0, 3000)
                : response,
                Method = context.Request.Method,
                Path = context.Request.Path,
                StatusCode = context.Response.StatusCode
            };

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<ILogAplikasiService>();
                await service.Create(log);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal simpan log");
            }

            //if (context.Request.Path.HasValue && !context.Request.Path.Value.Contains("/health"))
            //{
            //    var log = new LogAplikasiEntity
            //    {
            //        Id = Guid.NewGuid(),
            //        IpAddress = ip,
            //        RequestId = Guid.NewGuid().ToString(),
            //        RequestMessage = requestBody,
            //        ResponseMessage = response,
            //        Method = context.Request.Method,
            //        Path = context.Request.Path,
            //        StatusCode = context.Response.StatusCode
            //    };

            //    using (var scope = _scopeFactory.CreateScope())
            //    {
            //        var service = scope.ServiceProvider.GetRequiredService<ILogAplikasiService>();
            //        await service.Create(log);
            //    }
            //}

            _logger.LogInformation(
                "IP:{IP} Method:{Method} Path:{Path} Status:{Status}",
                ip,
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode
            );
        }
    }
}
