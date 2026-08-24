using Bi.Sss.Modernisasi.Library.Model.Dtos.Shared.Constant;
using Bi.Sss.Modernisasi.Library.Model.Messages.Request;
using Bi.Sss.Modernisasi.Moneter.Application.Helpers;
using Bi.Sss.Modernisasi.Moneter.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bi.Sss.Modernisasi.Moneter.Microservice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EtlKewajibanJangkaPendekController : ControllerBase
    {
        private readonly IEtlKewajibanJangkaPendekService _service;
        private readonly IResponseFactoryExecutor _responseFactory;

        public EtlKewajibanJangkaPendekController(IEtlKewajibanJangkaPendekService service, IResponseFactoryExecutor responseFactory)
        {
            _service = service;
            _responseFactory = responseFactory;
        }

        [HttpGet("get-template")]
        public async Task<IActionResult> GetTemplate([FromQuery] Guid sysFormTemplateId)
        {
            var response = await _service.GetTemplateAsync(sysFormTemplateId);
            if (response.KodeError != KodeErrorConstant.SUCCESS) return await _responseFactory.FailAsync<object>(response.KodeError!);
            if (response.Data == null) return await _responseFactory.NotFoundAsync<object>(KodeErrorConstant.ERR001);
            return await _responseFactory.SuccessAsync(response.Data);
        }

        [HttpPost("get-pagination-form")]
        public async Task<IActionResult> GetPaginationForm([FromQuery] Guid sysFormTemplateId, [FromBody] PagedRequestDynamicPObject request)
        {
            var response = await _service.GetPagedFormDataAsync(sysFormTemplateId, request);
            if (response.KodeError != KodeErrorConstant.SUCCESS) return await _responseFactory.FailAsync<object>(response.KodeError!);
            return await _responseFactory.SuccessAsync(response.Data!);
        }

        [HttpGet("menu-tabs")]
        public async Task<IActionResult> GetMenuTabs([FromQuery] Guid menuId)
        {
            var response = await _service.GetTabsByMenuIdAsync(menuId);
            if (response.KodeError != KodeErrorConstant.SUCCESS) return await _responseFactory.FailAsync<object>(response.KodeError!);
            return await _responseFactory.SuccessAsync(response.Data!);
        }

        [HttpGet("menu-tabs-debug")]
        [AllowAnonymous]
        public async Task<IActionResult> GetMenuTabsDebug([FromQuery] Guid menuId)
        {
            var response = await _service.GetTabsDebugAsync(menuId);
            if (response.KodeError != KodeErrorConstant.SUCCESS) return await _responseFactory.FailAsync<object>(response.KodeError!);
            return await _responseFactory.SuccessAsync(response.Data!);
        }
    }
}

