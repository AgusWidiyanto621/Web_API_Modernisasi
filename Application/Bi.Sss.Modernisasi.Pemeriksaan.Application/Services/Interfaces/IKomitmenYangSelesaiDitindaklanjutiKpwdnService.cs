using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Request;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Response;
using Bi.Sss.Modernisasi.Library.Model.Messages.Request;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces
{
    public interface IKomitmenYangSelesaiDitindaklanjutiKpwdnService
    {
        Task<PagedResponse<KomitmenYangSelesaiDitindaklanjutiKpwdnDto>> SearchAsync(PagedRequest req);

        Task<KomitmenYangSelesaiDitindaklanjutiKpwdnDto?> GetByIdAsync(int idk);

        Task<KomitmenYangSelesaiDitindaklanjutiKpwdnDto> CreateAsync(KomitmenYangSelesaiDitindaklanjutiKpwdnDto req);

        Task<KomitmenYangSelesaiDitindaklanjutiKpwdnDto?> UpdateAsync(KomitmenYangSelesaiDitindaklanjutiKpwdnDto req);

        Task<bool> DeleteAsync(int idk);

        // Dipakai LaporanController — beda dari SearchAsync(PagedRequest) di atas (dipakai
        // controller CRUD dedicated-nya): overload ini terima filter Jenis/Kategori dan
        // membungkus hasil dalam ResponseServiceModel, konsisten dgn service laporan lain.
        Task<ResponseServiceModel<PagedResponse<KomitmenYangSelesaiDitindaklanjutiKpwdnDto>>> SearchAsync(KomitmenYangTelahSelesaiDitindaklanjutiKpwdnRequestDto req);

        Task<ResponseServiceModel<List<KomitmenYangSelesaiDitindaklanjutiKpwdnDto>>> DownloadAsync(KomitmenYangTelahSelesaiDitindaklanjutiKpwdnRequestDto req);
    }
}
