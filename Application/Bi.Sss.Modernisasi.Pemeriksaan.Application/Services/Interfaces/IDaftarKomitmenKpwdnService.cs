using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Request;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Response;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.SharedService;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;


namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces
{
    public interface IDaftarKomitmenKpwdnService : ISharedService<DaftarKomitmenKpwdnEntity>
    {
        Task<ResponseServiceModel<PagedResponse<DaftarKomitmenKpwdnDto>>> SearchDataAsync(DaftarKomitmenKwpdnRequestDto req);
        Task<ResponseServiceModel<List<DaftarKomitmenKpwdnDto>>> DownloadAsync(DaftarKomitmenKwpdnRequestDto req);
    }
}
