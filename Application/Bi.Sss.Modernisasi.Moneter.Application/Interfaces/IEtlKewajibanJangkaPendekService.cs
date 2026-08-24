using Bi.Sss.Modernisasi.Library.Model.Dtos.Tikmi.Response.SysForm;
using Bi.Sss.Modernisasi.Library.Model.Messages.Request;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bi.Sss.Modernisasi.Moneter.Application.Interfaces
{
    public interface IEtlKewajibanJangkaPendekService
    {
        Task<ResponseServiceModel<FormTemplateDto?>> GetTemplateAsync(Guid sysFormTemplateId);
        Task<ResponseServiceModel<PagedResponse<Dictionary<string, string>>>> GetPagedFormDataAsync(Guid sysFormTemplateId, PagedRequestDynamicPObject request);
        Task<ResponseServiceModel<List<MenuFormTabDto>>> GetTabsByMenuIdAsync(Guid menuId);
        Task<ResponseServiceModel<object>> GetTabsDebugAsync(Guid menuId);
    }
}
