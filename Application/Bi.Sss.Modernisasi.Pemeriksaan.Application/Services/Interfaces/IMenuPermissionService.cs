using Bi.Sss.Modernisasi.Library.Model.Permissions.Menus;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces
{    
    public interface IMenuPermissionService
    { 
        Task<MenuPermissionResult> ValidateAsync(
            Guid userId,
            string controllerName,
            string endpointRouteName);
    }
}
