using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Request;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Shared.Constant;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Helpers;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Microservice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DaftarKomitmenKpwdnController : ControllerBase
    {

        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;
        private readonly ILogger<DaftarKomitmenKpwdnController> _logger;
        private readonly IDaftarKomitmenKpwdnService _daftarKomitmenKpwdnService;
        private readonly IResponseFactoryExecutor _responseFactoryExecutor;

        public DaftarKomitmenKpwdnController(
           ILogger<DaftarKomitmenKpwdnController> logger,
           IDaftarKomitmenKpwdnService daftarKomitmenKpwdnService,
           IResponseFactoryExecutor responseFactoryExecutor)
        {
            _logger = logger;
            _daftarKomitmenKpwdnService = daftarKomitmenKpwdnService;
            _responseFactoryExecutor = responseFactoryExecutor;
        }

        [HttpPost("search")]
        public async Task<IActionResult> GetDaftarKomitmenKpwdn(DaftarKomitmenKwpdnRequestDto req)
        {

            try
            {

                var result = await _daftarKomitmenKpwdnService
                .SearchDataAsync(req);

                if (result == null)
                    return NotFound();

                if (!result.Data.Items.Any())
                    return await _responseFactoryExecutor.FailAsync<object>(result.KodeError!);

                return await _responseFactoryExecutor.SuccessAsync(result);


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{ClassName}-{Method}", GetType().Name, GetActualAsyncMethodName());
                return await _responseFactoryExecutor.ErrorAsync<object>(KodeErrorConstant.ERR500);
            }
        }

        [HttpPost("download")]
        public async Task<IActionResult> DownloadDaftarKomitmenKpwdn(DaftarKomitmenKwpdnRequestDto req)
        {

            try
            {

                var result = await _daftarKomitmenKpwdnService
                .DownloadAsync(req);

                if (result == null)
                    return NotFound();

                if (!result.Data.Any())
                    return await _responseFactoryExecutor.FailAsync<object>(result.KodeError!);

                return await _responseFactoryExecutor.SuccessAsync(result);


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{ClassName}-{Method}", GetType().Name, GetActualAsyncMethodName());
                return await _responseFactoryExecutor.ErrorAsync<object>(KodeErrorConstant.ERR500);
            }
        }
    }
}
