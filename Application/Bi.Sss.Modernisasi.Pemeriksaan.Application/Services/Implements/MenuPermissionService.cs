using Bi.Sss.Modernisasi.Library.Caches.RedisCache;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Administration.Response.Pengguna;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Administration.Response.Rbac;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Reflection;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Shared.Constant;
using Bi.Sss.Modernisasi.Library.Model.Settings;
using Bi.Sss.Modernisasi.Library.Model.Permissions.Menus;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Implements
{   
    public class MenuPermissionService : IMenuPermissionService
    {
        private readonly ICacheService _cacheService;
        private readonly AuthorizationMappingSettings _mapping;
        private readonly ILogger<MenuPermissionService> _logger;
       
        public MenuPermissionService(
            ICacheService cacheService,
            IOptions<AuthorizationMappingSettings> options,
            ILogger<MenuPermissionService> logger)
        {
            _cacheService = cacheService;
            _mapping = options.Value;
            _logger = logger;
        }

        public async Task<MenuPermissionResult> ValidateAsync(
            Guid userId,
            string controllerName,
            string endpointRouteName)
        {
            var accessName = GetAccessNameFromConfig(endpointRouteName, _mapping.EndpointAccessMap);

            if (string.IsNullOrWhiteSpace(accessName))
                return Allowed();

            var userAccess = await GetUserAccessAsync(userId);

            if (userAccess == null)
                return Forbidden("Data akses user tidak ditemukan di Redis", controllerName, endpointRouteName);

            var menuSlug = GetMenuSlugFromConfig(controllerName, _mapping.ControllerMenuMap);

            if (string.IsNullOrWhiteSpace(menuSlug))
            {
                return Forbidden(
                    "Controller belum terdaftar pada ControllerMenuMap",
                    controllerName,
                    endpointRouteName);
            }

            var menus = FlattenMenus(userAccess.Menu ?? new List<RbacMenuDto>());
            var currentMenu = FindMenuByConfiguredSlug(menus, menuSlug);

            if (currentMenu == null)
            {
                return Forbidden(
                    "Menu tidak ditemukan pada akses user",
                    controllerName,
                    endpointRouteName,
                    mappedMenu: menuSlug);
            }

            var allowed = HasAccessByPropertyName(currentMenu, accessName);

            if (allowed)
                return Allowed();

            return Forbidden(
                "Forbidden",
                controllerName,
                endpointRouteName,
                mappedMenu: menuSlug,
                menu: currentMenu.NamaMenu,
                url: currentMenu.Url,
                requiredAccess: accessName);
        }

        private async Task<PenggunaSessionStateDto?> GetUserAccessAsync(Guid userId)
        {
            try
            {
                return await _cacheService.GetAsync<PenggunaSessionStateDto>(
                    RedisKeyConstant.SessionUser(userId.ToString()));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal membaca session RBAC user {UserId} dari Redis.", userId);
                return null;
            }
        }

        private static string? GetAccessNameFromConfig(
            string endpointRouteName,
            Dictionary<string, string> endpointAccessMap)
        {
            if (endpointAccessMap == null || endpointAccessMap.Count == 0)
                return null;

            var normalizedRoute = NormalizeKey(endpointRouteName);
            var match = endpointAccessMap.FirstOrDefault(x => NormalizeKey(x.Key) == normalizedRoute);

            return string.IsNullOrWhiteSpace(match.Value)
                ? null
                : match.Value;
        }

        private static List<RbacMenuDto> FlattenMenus(List<RbacMenuDto> menus)
        {
            var result = new List<RbacMenuDto>();

            if (menus == null || menus.Count == 0)
                return result;

            foreach (var menu in menus)
            {
                result.Add(menu);

                if (menu.Children != null && menu.Children.Any())
                    result.AddRange(FlattenMenus(menu.Children));
            }

            return result;
        }

        private static RbacMenuDto? FindMenuByConfiguredSlug(
            List<RbacMenuDto> menus,
            string menuSlug)
        {
            var normalizedMenuSlug = NormalizeForUrlCompare(menuSlug);

            return menus.FirstOrDefault(menu =>
                !string.IsNullOrWhiteSpace(menu.Url) &&
                NormalizeForUrlCompare(menu.Url).Contains(normalizedMenuSlug));
        }

        private static string? GetMenuSlugFromConfig(
            string controllerName,
            Dictionary<string, string> controllerMenuMap)
        {
            if (controllerMenuMap == null || controllerMenuMap.Count == 0)
                return null;

            var match = controllerMenuMap.FirstOrDefault(x =>
                NormalizeKey(x.Key) == NormalizeKey(controllerName));

            return string.IsNullOrWhiteSpace(match.Value)
                ? null
                : match.Value;
        }

        private static bool HasAccessByPropertyName(
            RbacAksesMenuDto menu,
            string accessName)
        {
            var property = typeof(RbacAksesMenuDto).GetProperty(
                accessName,
                BindingFlags.IgnoreCase |
                BindingFlags.Public |
                BindingFlags.Instance);

            if (property == null)
                return false;

            var value = property.GetValue(menu);

            if (value is int intValue)
                return intValue == 1;

            if (value is bool boolValue)
                return boolValue;

            return false;
        }

        private static MenuPermissionResult Allowed()
        {
            return new MenuPermissionResult
            {
                IsAllowed = true,
                StatusCode = StatusCodes.Status200OK
            };
        }

        private static MenuPermissionResult Forbidden(
            string message,
            string controller,
            string endpoint,
            string? mappedMenu = null,
            string? menu = null,
            string? url = null,
            string? requiredAccess = null)
        {
            return new MenuPermissionResult
            {
                IsAllowed = false,
                StatusCode = StatusCodes.Status403Forbidden,
                Message = message,
                Controller = controller,
                Endpoint = endpoint,
                MappedMenu = mappedMenu,
                Menu = menu,
                Url = url,
                RequiredAccess = requiredAccess
            };
        }

        private static string NormalizeKey(string value)
        {
            return value
                .Trim()
                .Replace("_", "-")
                .ToLowerInvariant();
        }

        private static string NormalizeForUrlCompare(string value)
        {
            return value
                .Trim()
                .Replace("_", "")
                .Replace("-", "")
                .Replace("/", "")
                .ToLowerInvariant();
        }
    }
}
