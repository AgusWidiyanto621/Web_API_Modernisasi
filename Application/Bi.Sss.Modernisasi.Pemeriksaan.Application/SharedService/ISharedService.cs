using Bi.Sss.Modernisasi.EFRepository.Services.BaseService;
using Bi.Sss.Modernisasi.Library.Model.Messages.Request;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.SharedService
{
    public interface ISharedService<T> : IBaseEFService<T> where T : class
    {
        Task<PagedResponse<TDto>> PagedResponseEntity<TDto>(PagedRequest request) where TDto : new();
    }
}
