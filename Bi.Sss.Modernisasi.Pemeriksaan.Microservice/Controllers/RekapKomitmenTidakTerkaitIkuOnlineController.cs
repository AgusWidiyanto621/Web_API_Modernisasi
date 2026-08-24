using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.RekapEksekutif.Request;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Shared.Constant;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Helpers;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Microservice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RekapKomitmenTidakTerkaitIkuOnlineController : ControllerBase
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;
        private readonly ILogger<RekapKomitmenTidakTerkaitIkuOnlineController> _logger;
        private readonly IRekapKomitmenTidakTerkaitIkuOnlineService _rekapKomitmenTidakTerkaitIkuOnlineService;
        private readonly IResponseFactoryExecutor _responseFactoryExecutor;

        public RekapKomitmenTidakTerkaitIkuOnlineController(
            ILogger<RekapKomitmenTidakTerkaitIkuOnlineController> logger,
            IRekapKomitmenTidakTerkaitIkuOnlineService rekapKomitmenTidakTerkaitIkuOnlineService,
            IResponseFactoryExecutor responseFactoryExecutor)
        {
            _logger = logger;
            _rekapKomitmenTidakTerkaitIkuOnlineService = rekapKomitmenTidakTerkaitIkuOnlineService;
            _responseFactoryExecutor = responseFactoryExecutor;
        }

        [HttpPost("search")]
        public async Task<IActionResult> GetRekapKomitmenTidakTerkaitIkuOnline(RekapKomitmenRequestDto req)
        {

            try
            {

                var result = await _rekapKomitmenTidakTerkaitIkuOnlineService
                .SearchAsync(req);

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
        public async Task<IActionResult> DownloadRekapKomitmenTidakTerkaitIkuOnline(RekapKomitmenRequestDto req)
        {

            try
            {

                var result = await _rekapKomitmenTidakTerkaitIkuOnlineService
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
