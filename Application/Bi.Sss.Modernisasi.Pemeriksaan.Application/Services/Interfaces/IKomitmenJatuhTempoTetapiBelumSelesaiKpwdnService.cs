using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Request;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Response;
using Bi.Sss.Modernisasi.Library.Model.Messages.Request;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces
{
    public interface IKomitmenJatuhTempoTetapiBelumSelesaiKpwdnService
    {
        Task<PagedResponse<KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto>> SearchAsync(PagedRequest req);

        Task<KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto?> GetByIdAsync(int idk);

        Task<KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto> CreateAsync(KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto req);

        Task<KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto?> UpdateAsync(KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto req);

        Task<bool> DeleteAsync(int idk);

        // Dipakai LaporanController — beda dari SearchAsync(PagedRequest) di atas (dipakai
        // controller CRUD dedicated-nya): overload ini terima filter Jenis/Kategori dan
        // membungkus hasil dalam ResponseServiceModel, konsisten dgn service laporan lain.
        Task<ResponseServiceModel<PagedResponse<KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto>>> SearchAsync(KomitmenJatuhTempoTetapiBelumSelesaiKpwdnRequestDto req);

        Task<ResponseServiceModel<List<KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto>>> DownloadAsync(KomitmenJatuhTempoTetapiBelumSelesaiKpwdnRequestDto req);
    }
}
