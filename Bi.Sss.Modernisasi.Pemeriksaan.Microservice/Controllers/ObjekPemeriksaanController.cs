using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.AdministrasiPemeriksaan.Request.ObjekPemeriksaan;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.AdministrasiPemeriksaan.Response.ObjekPemeriksaan;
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
    public class ObjekPemeriksaanController : ControllerBase
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<ObjekPemeriksaanController> _logger;
        private readonly IObjekPemeriksaanService _objekPemeriksaanService;
        private readonly IResponseFactoryExecutor _responseFactoryExecutor;

        public ObjekPemeriksaanController(
          ILogger<ObjekPemeriksaanController> logger,
          IObjekPemeriksaanService objekPemeriksaanService,
          IResponseFactoryExecutor responseFactoryExecutor)
        {
            _logger = logger;
            _objekPemeriksaanService = objekPemeriksaanService;
            _responseFactoryExecutor = responseFactoryExecutor;
        }

        [HttpPost("search")]
        public async Task<IActionResult> GetObjekPemeriksaan(ObjekPemeriksaanRequestDto req)
        {

            try
            {

                var result = await _objekPemeriksaanService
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
        public async Task<IActionResult> DownloadObjekPemeriksaan(ObjekPemeriksaanRequestDto req)
        {

            try
            {

                var result = await _objekPemeriksaanService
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

        [HttpPost("create")]
        public async Task<IActionResult> CreateObjekPemeriksaan(ObjekPemeriksaanDto req)
        {

            try
            {

                var result = await _objekPemeriksaanService
                .InsertAsync(req);

                if (result == null)
                    return NotFound();

                if (result.Data == null)
                    return await _responseFactoryExecutor.FailAsync<object>(result.KodeError!);

                return await _responseFactoryExecutor.SuccessAsync(result);


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{ClassName}-{Method}", GetType().Name, GetActualAsyncMethodName());
                return await _responseFactoryExecutor.ErrorAsync<object>(KodeErrorConstant.ERR500);
            }
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateObjekPemeriksaan(ObjekPemeriksaanDto req)
        {

            try
            {

                var result = await _objekPemeriksaanService
                .UpdateAsync(req);

                if (result == null)
                    return NotFound();

                if (result.Data == null)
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
