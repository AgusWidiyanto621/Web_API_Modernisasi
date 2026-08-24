using Bi.Sss.Modernisasi.Library.Caches.RedisCache;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Administration.Response.KodeError;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Shared.Constant;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Helpers
{
    public class KodeErrorService : IKodeErrorService
    {
        private readonly ICacheService _cacheService;

        public KodeErrorService(ICacheService cacheService)
        {
            _cacheService = cacheService;
        }

        public async Task<ResponseServiceModel<KodeErrorDto?>> GetKodeErrorAsync(string code)
        {
            try
            {
                var cache = await _cacheService.GetAsync<List<KodeErrorDto>>(RedisKeyConstant.KodeError);

                if (cache != null)
                {
                    KodeErrorDto? kodeErrorDto = cache.FirstOrDefault(x =>
                        x.KodeError != null && x.KodeError.Equals(code, StringComparison.OrdinalIgnoreCase));

                    string kodeError = kodeErrorDto != null ? KodeErrorConstant.SUCCESS : KodeErrorConstant.ERR001;

                    return ResponseServiceFactory.SetResponseService<KodeErrorDto?>(kodeError, kodeErrorDto);
                }
            }
            catch
            {
                // Redis unavailable — return fallback so controller can still respond
            }

            return ResponseServiceFactory.SetResponseService<KodeErrorDto?>(KodeErrorConstant.ERR001, null);
        }
    }
}
