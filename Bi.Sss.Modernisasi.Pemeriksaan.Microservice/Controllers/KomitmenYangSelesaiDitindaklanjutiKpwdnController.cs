using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Response;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Shared.Constant;
using Bi.Sss.Modernisasi.Library.Model.Messages.Request;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Helpers;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Microservice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class KomitmenYangSelesaiDitindaklanjutiKpwdnController : ControllerBase
    {
        private readonly ILogger<KomitmenYangSelesaiDitindaklanjutiKpwdnController> _logger;
        private readonly IKomitmenYangSelesaiDitindaklanjutiKpwdnService _service;
        private readonly IResponseFactoryExecutor _responseFactoryExecutor;

        public KomitmenYangSelesaiDitindaklanjutiKpwdnController(
            ILogger<KomitmenYangSelesaiDitindaklanjutiKpwdnController> logger,
            IKomitmenYangSelesaiDitindaklanjutiKpwdnService service,
            IResponseFactoryExecutor responseFactoryExecutor)
        {
            _logger = logger;
            _service = service;
            _responseFactoryExecutor = responseFactoryExecutor;
        }

        [HttpPost("search")]
        public async Task<IActionResult> Search(PagedRequest req)
        {
            try
            {
                var result = await _service.SearchAsync(req);
                return await _responseFactoryExecutor.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "KomitmenYangSelesaiDitindaklanjutiKpwdnController.Search gagal");
                return await _responseFactoryExecutor.ErrorAsync<object?>(KodeErrorConstant.ERR500);
            }
        }

        [HttpPost("get-by-id")]
        public async Task<IActionResult> GetById(RequestIntId req)
        {
            try
            {
                var result = await _service.GetByIdAsync(req.Id);
                if (result is null)
                    return await _responseFactoryExecutor.NotFoundAsync<KomitmenYangSelesaiDitindaklanjutiKpwdnDto>("KYS4040");

                return await _responseFactoryExecutor.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "KomitmenYangSelesaiDitindaklanjutiKpwdnController.GetById gagal");
                return await _responseFactoryExecutor.ErrorAsync<object?>(KodeErrorConstant.ERR500);
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(KomitmenYangSelesaiDitindaklanjutiKpwdnDto req)
        {
            try
            {
                var result = await _service.CreateAsync(req);
                return await _responseFactoryExecutor.CreatedAsync(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "KomitmenYangSelesaiDitindaklanjutiKpwdnController.Create gagal");
                return await _responseFactoryExecutor.ErrorAsync<object?>(KodeErrorConstant.ERR500);
            }
        }

        [HttpPost("update")]
        public async Task<IActionResult> Update(KomitmenYangSelesaiDitindaklanjutiKpwdnDto req)
        {
            try
            {
                var result = await _service.UpdateAsync(req);
                if (result is null)
                    return await _responseFactoryExecutor.NotFoundAsync<KomitmenYangSelesaiDitindaklanjutiKpwdnDto>("KYS4040");

                return await _responseFactoryExecutor.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "KomitmenYangSelesaiDitindaklanjutiKpwdnController.Update gagal");
                return await _responseFactoryExecutor.ErrorAsync<object?>(KodeErrorConstant.ERR500);
            }
        }

        [HttpPost("delete")]
        public async Task<IActionResult> Delete(RequestIntId req)
        {
            try
            {
                var deleted = await _service.DeleteAsync(req.Id);
                if (!deleted)
                    return await _responseFactoryExecutor.NotFoundAsync<object?>("KYS4040");

                return await _responseFactoryExecutor.SuccessAsync<object?>(null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "KomitmenYangSelesaiDitindaklanjutiKpwdnController.Delete gagal");
                return await _responseFactoryExecutor.ErrorAsync<object?>(KodeErrorConstant.ERR500);
            }
        }
    }
}
