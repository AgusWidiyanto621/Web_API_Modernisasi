using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Request.PemeriksaanKomitmen;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Response.PemeriksaanKomitmen;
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
    public class PemeriksaanKomitmenController : ControllerBase
    {
        private readonly ILogger<PemeriksaanKomitmenController> _logger;
        private readonly IPemeriksaanKomitmenService _service;
        private readonly IResponseFactoryExecutor _responseFactoryExecutor;

        public PemeriksaanKomitmenController(
            ILogger<PemeriksaanKomitmenController> logger,
            IPemeriksaanKomitmenService service,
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
                _logger.LogError(ex, "PemeriksaanKomitmenController.Search gagal");
                return await _responseFactoryExecutor.ErrorAsync<object?>(KodeErrorConstant.ERR500);
            }
        }

        [HttpPost("get-by-id")]
        public async Task<IActionResult> GetById(RequestId requestId)
        {
            try
            {
                var result = await _service.GetByIdAsync(requestId.Id);
                if (result is null)
                    return await _responseFactoryExecutor.NotFoundAsync<PemeriksaanKomitmenDto>("PMK4040");

                return await _responseFactoryExecutor.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PemeriksaanKomitmenController.GetById gagal");
                return await _responseFactoryExecutor.ErrorAsync<object?>(KodeErrorConstant.ERR500);
            }
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(PemeriksaanKomitmenRequestDto req)
        {
            try
            {
                var result = await _service.CreateAsync(req);
                return await _responseFactoryExecutor.CreatedAsync(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PemeriksaanKomitmenController.Create gagal");
                return await _responseFactoryExecutor.ErrorAsync<object?>(KodeErrorConstant.ERR500);
            }
        }

        [HttpPost("update")]
        public async Task<IActionResult> Update(PemeriksaanKomitmenRequestDto req)
        {
            try
            {
                var result = await _service.UpdateAsync(req);
                if (result is null)
                    return await _responseFactoryExecutor.NotFoundAsync<PemeriksaanKomitmenDto>("PMK4040");

                return await _responseFactoryExecutor.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PemeriksaanKomitmenController.Update gagal");
                return await _responseFactoryExecutor.ErrorAsync<object?>(KodeErrorConstant.ERR500);
            }
        }

        [HttpPost("delete")]
        public async Task<IActionResult> Delete(RequestId requestId)
        {
            try
            {
                var deleted = await _service.DeleteAsync(requestId.Id);
                if (!deleted)
                    return await _responseFactoryExecutor.NotFoundAsync<object?>("PMK4040");

                return await _responseFactoryExecutor.SuccessAsync<object?>(null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PemeriksaanKomitmenController.Delete gagal");
                return await _responseFactoryExecutor.ErrorAsync<object?>(KodeErrorConstant.ERR500);
            }
        }

        [HttpPost("upload-dokumen")]
        [RequestSizeLimit(20_971_520)] // 20 MB
        public async Task<IActionResult> UploadDokumen([FromForm] Guid id, [FromForm] IFormFile file)
        {
            try
            {
                var uploaded = await _service.UploadDokumenAsync(id, file);
                if (!uploaded)
                    return await _responseFactoryExecutor.NotFoundAsync<object?>("PMK4040");

                return await _responseFactoryExecutor.SuccessAsync<object?>(null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PemeriksaanKomitmenController.UploadDokumen gagal");
                return await _responseFactoryExecutor.ErrorAsync<object?>(KodeErrorConstant.ERR500);
            }
        }

        [HttpGet("download-dokumen/{id:guid}")]
        public async Task<IActionResult> DownloadDokumen(Guid id)
        {
            try
            {
                var result = await _service.DownloadDokumenAsync(id);
                if (result is null)
                    return await _responseFactoryExecutor.NotFoundAsync<object?>("PMK4040");

                return File(result.Value.Bytes, result.Value.ContentType, result.Value.FileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PemeriksaanKomitmenController.DownloadDokumen gagal");
                return await _responseFactoryExecutor.ErrorAsync<object?>(KodeErrorConstant.ERR500);
            }
        }
    }
}
