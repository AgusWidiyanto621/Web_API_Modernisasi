using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Request.PemeriksaanKomitmen;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Response.PemeriksaanKomitmen;
using Bi.Sss.Modernisasi.Library.Model.Messages.Request;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using Microsoft.AspNetCore.Http;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces
{
    public interface IPemeriksaanKomitmenService
    {
        Task<PagedResponse<PemeriksaanKomitmenDto>> SearchAsync(PagedRequest req);

        Task<PemeriksaanKomitmenDto?> GetByIdAsync(Guid id);

        Task<PemeriksaanKomitmenDto> CreateAsync(PemeriksaanKomitmenRequestDto req);

        Task<PemeriksaanKomitmenDto?> UpdateAsync(PemeriksaanKomitmenRequestDto req);

        Task<bool> DeleteAsync(Guid id);

        Task<bool> UploadDokumenAsync(Guid id, IFormFile file);

        Task<(byte[] Bytes, string FileName, string ContentType)?> DownloadDokumenAsync(Guid id);
    }
}
