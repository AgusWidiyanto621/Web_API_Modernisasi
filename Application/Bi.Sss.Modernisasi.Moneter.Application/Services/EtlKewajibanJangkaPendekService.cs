using Bi.Sss.Modernisasi.Library.Model.Dtos.Shared.Constant;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Tikmi.Response.SysForm;
using Bi.Sss.Modernisasi.Library.Model.Messages.Request;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using Bi.Sss.Modernisasi.Moneter.Application.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bi.Sss.Modernisasi.Moneter.Application.Services
{
    public class EtlKewajibanJangkaPendekService : IEtlKewajibanJangkaPendekService
    {
        private readonly ILogger<EtlKewajibanJangkaPendekService> _logger;
        private readonly ISysFormRepository _sysFormRepository;

        public EtlKewajibanJangkaPendekService(ILogger<EtlKewajibanJangkaPendekService> logger, ISysFormRepository sysFormRepository)
        {
            _logger = logger;
            _sysFormRepository = sysFormRepository;
        }

        public async Task<ResponseServiceModel<FormTemplateDto?>> GetTemplateAsync(Guid sysFormTemplateId)
        {
            var kodeError = KodeErrorConstant.ERR002;
            FormTemplateDto? data = null;
            try { data = await _sysFormRepository.GetTemplateByTemplateIdAsync(sysFormTemplateId); kodeError = KodeErrorConstant.SUCCESS; }
            catch (Exception ex) { _logger.LogWarning(ex, "GetTemplateAsync gagal"); }
            return ResponseServiceFactory.SetResponseService(kodeError, data);
        }

        public async Task<ResponseServiceModel<PagedResponse<Dictionary<string, string>>>> GetPagedFormDataAsync(Guid sysFormTemplateId, PagedRequestDynamicPObject request)
        {
            var kodeError = KodeErrorConstant.ERR002;
            PagedResponse<Dictionary<string, string>> data = new([], 0, 1, 10);
            try { data = await _sysFormRepository.GetPagedFormDataByTemplateIdAsync(sysFormTemplateId, request); kodeError = KodeErrorConstant.SUCCESS; }
            catch (Exception ex) { _logger.LogWarning(ex, "GetPagedFormDataAsync gagal"); }
            return ResponseServiceFactory.SetResponseService(kodeError, data);
        }

        public async Task<ResponseServiceModel<List<MenuFormTabDto>>> GetTabsByMenuIdAsync(Guid menuId)
        {
            var kodeError = KodeErrorConstant.ERR002;
            List<MenuFormTabDto> data = [];
            try { data = await _sysFormRepository.GetTabsByMenuIdAsync(menuId); kodeError = KodeErrorConstant.SUCCESS; }
            catch (Exception ex) { _logger.LogWarning(ex, "GetTabsByMenuIdAsync gagal"); }
            return ResponseServiceFactory.SetResponseService(kodeError, data);
        }

        public async Task<ResponseServiceModel<object>> GetTabsDebugAsync(Guid menuId)
        {
            var kodeError = KodeErrorConstant.ERR002;
            object data = new();
            try { data = await _sysFormRepository.GetTabsDebugAsync(menuId); kodeError = KodeErrorConstant.SUCCESS; }
            catch (Exception ex) { _logger.LogWarning(ex, "GetTabsDebugAsync gagal"); }
            return ResponseServiceFactory.SetResponseService(kodeError, data);
        }
    }
}
