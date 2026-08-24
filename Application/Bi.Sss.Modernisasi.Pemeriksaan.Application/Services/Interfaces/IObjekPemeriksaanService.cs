
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.AdministrasiPemeriksaan.Request.ObjekPemeriksaan;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.AdministrasiPemeriksaan.Response.ObjekPemeriksaan;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.SharedService;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;


namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces
{
    public interface IObjekPemeriksaanService : ISharedService<ObjekPemeriksaanEntity>
    {
        Task<ResponseServiceModel<PagedResponse<ObjekPemeriksaanDto>>> SearchAsync(ObjekPemeriksaanRequestDto req);
        Task<ResponseServiceModel<List<ObjekPemeriksaanDto>>> DownloadAsync(ObjekPemeriksaanRequestDto req);
        Task<ResponseServiceModel<ObjekPemeriksaanDto>> InsertAsync(ObjekPemeriksaanDto req);
        Task<ResponseServiceModel<ObjekPemeriksaanDto>> UpdateAsync(ObjekPemeriksaanDto req);
    }
}
