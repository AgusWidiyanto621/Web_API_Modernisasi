using Bi.Sss.Modernisasi.Library.Model.Dtos.EtlMetadata;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Shared.Constant;
using Bi.Sss.Modernisasi.Moneter.Application.Helpers;

using Bi.Sss.Modernisasi.Moneter.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace Bi.Sss.Modernisasi.Moneter.Microservice.Controllers
{
    [Route("api/summary-uln")]
    [ApiController]
    [Authorize]
    public class SummaryUlnController : ControllerBase
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<SummaryUlnController> _logger;
        private readonly ISummaryULNService _summaryULNService;
        private readonly IResponseFactoryExecutor _responseFactoryExecutor;
        public SummaryUlnController(
           ILogger<SummaryUlnController> logger,
           ISummaryULNService summaryULNService,
          
           IResponseFactoryExecutor responseFactoryExecutor)
        {
            _logger = logger;
            _summaryULNService = summaryULNService;
            _responseFactoryExecutor = responseFactoryExecutor;
        }

        [HttpPost("data-grid")]
        public async Task<IActionResult> GetDataGrid([FromBody] Bi.Sss.Modernisasi.Library.Model.Etl.DataGridPageRequest req)
        {
            try
            {
                var result = await _summaryULNService
                    .GetDataGridAsync(req);

                if (result == null || result.Data == null)
                    return NotFound();

                if (result.Data.Items == null ||
                    !result.Data.Items.Any())
                {
                    return await _responseFactoryExecutor
                        .FailAsync<object>(result.KodeError!);
                }

                return await _responseFactoryExecutor
                    .SuccessAsync(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "{ClassName}-{Method}",
                    GetType().Name,
                    GetActualAsyncMethodName());

                return await _responseFactoryExecutor
                    .ErrorAsync<object>(
                        KodeErrorConstant.ERR500);
            }
        }

        [HttpPost("pivot-data")]
        public async Task<IActionResult> GetPivotData([FromBody] PivotDataRequest req)
        {
            try
            {
                var result = await _summaryULNService.GetPivotDataAsync(req);

                if (result == null || result.Data == null)
                    return NotFound();

                if (result.Data.Items == null || !result.Data.Items.Any())
                {
                    return await _responseFactoryExecutor
                        .FailAsync<object>(result.KodeError!);
                }

                return await _responseFactoryExecutor.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "{ClassName}-{Method}",
                    GetType().Name,
                    GetActualAsyncMethodName());

                return await _responseFactoryExecutor
                    .ErrorAsync<object>(KodeErrorConstant.ERR500);
            }
        }

        [HttpPost("meta-mapping-data")]
        public async Task<IActionResult> GetMetaMappingData([FromBody] MetaMappingDataRequest req)
        {
            try
            {
                var result = await _summaryULNService.GetMetaMappingDataAsync(req);

                if (result == null || result.Data == null)
                    return NotFound();

                if (result.Data.Items == null || !result.Data.Items.Any())
                {
                    return await _responseFactoryExecutor
                        .FailAsync<object>(result.KodeError!);
                }

                return await _responseFactoryExecutor.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "{ClassName}-{Method}",
                    GetType().Name,
                    GetActualAsyncMethodName());

                return await _responseFactoryExecutor
                    .ErrorAsync<object>(KodeErrorConstant.ERR500);
            }
        }

    }
}
