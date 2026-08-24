using Bi.Sss.Modernisasi.Library.Helpers.CurrentUsers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using Bi.Sss.Modernisasi.Library.Model.Permissions.Menus;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Middlewares
{
    public class MenuPermissionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<MenuPermissionMiddleware> _logger;

        public MenuPermissionMiddleware(
            RequestDelegate next,
            ILogger<MenuPermissionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
      
        public async Task InvokeAsync(
            HttpContext context,
            ICurrentUserService currentUserService,
            IMenuPermissionService menuPermissionService)
        {
            var endpoint = context.GetEndpoint();

            if (ShouldSkipEndpoint(endpoint))
            {
                await _next(context);
                return;
            }

            var actionDescriptor = endpoint!.Metadata.GetMetadata<ControllerActionDescriptor>();

            if (actionDescriptor == null)
            {
                await _next(context);
                return;
            }

            var controllerName = actionDescriptor.ControllerName;
            var endpointRouteName = GetLastRouteSegment(endpoint);

            if (string.IsNullOrWhiteSpace(controllerName) ||
                string.IsNullOrWhiteSpace(endpointRouteName))
            {
                await _next(context);
                return;
            }

            if (context.User?.Identity?.IsAuthenticated != true)
            {
                await WriteUnauthorizedAsync(context, "Unauthorized");
                return;
            }

            var parsedUserId = GetUserId(currentUserService);

            if (parsedUserId == null)
            {
                await WriteUnauthorizedAsync(context, "UserId tidak ditemukan pada token");
                return;
            }

            var result = await menuPermissionService.ValidateAsync(
                parsedUserId.Value,
                controllerName,
                endpointRouteName);

            if (!result.IsAllowed)
            {
                await WriteForbiddenAsync(context, result);
                return;
            }

            await _next(context);
        }

        private Guid? GetUserId(ICurrentUserService currentUserService)
        {
            try
            {
                var userId = currentUserService.UserId;
                return userId == Guid.Empty ? null : userId;
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "User id tidak ditemukan atau tidak valid pada token.");
                return null;
            }
        }

        private static bool ShouldSkipEndpoint(Endpoint? endpoint)
        {
            if (endpoint == null)
                return true;

            return endpoint.Metadata.GetMetadata<IAllowAnonymous>() != null;
        }

        private static string? GetLastRouteSegment(Endpoint endpoint)
        {
            if (endpoint is not RouteEndpoint routeEndpoint)
                return null;

            var rawText = routeEndpoint.RoutePattern.RawText;

            if (string.IsNullOrWhiteSpace(rawText))
                return null;

            var segments = rawText
                .Split('/', StringSplitOptions.RemoveEmptyEntries)
                .Where(x => !IsRouteParameter(x))
                .ToList();

            if (!segments.Any())
                return null;

            return segments.Last();
        }

        private static bool IsRouteParameter(string value)
        {
            return value.StartsWith("{") && value.EndsWith("}");
        }

        private static async Task WriteUnauthorizedAsync(HttpContext context, string message)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                message
            });
        }

        private static async Task WriteForbiddenAsync(
            HttpContext context,
            MenuPermissionResult result)
        {
            context.Response.StatusCode = result.StatusCode;
            await context.Response.WriteAsJsonAsync(new
            {
                message = result.Message,
                controller = result.Controller,
                endpoint = result.Endpoint,
                mappedMenu = result.MappedMenu,
                menu = result.Menu,
                url = result.Url,
                requiredAccess = result.RequiredAccess
            });
        }
    }
}
