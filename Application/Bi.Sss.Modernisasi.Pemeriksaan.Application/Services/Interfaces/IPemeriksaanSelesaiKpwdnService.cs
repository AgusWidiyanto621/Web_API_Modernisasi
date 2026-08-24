using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Request;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Response;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.SharedService;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces
{
    public interface IPemeriksaanSelesaiKpwdnService : ISharedService<PemeriksaanSelesaiKpwdnEntity>
    {
        Task<ResponseServiceModel<PagedResponse<PemeriksaanSelesaiKpwdnDto>>> SearchAsync(PemeriksaanSelesaiKpwdnRequestDto req);
        Task<ResponseServiceModel<List<PemeriksaanSelesaiKpwdnDto>>> DownloadAsync(PemeriksaanSelesaiKpwdnRequestDto req);
    }
}
