using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.RekapEksekutif.Request;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.RekapEksekutif.Response;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.SharedService;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces
{
    public interface IGrafikService : ISharedService<GrafikEntity>
    {
        Task<ResponseServiceModel<PagedResponse<GrafikDto>>> SearchAsync(GrafikRequestDto req);
        Task<ResponseServiceModel<List<GrafikDto>>> DownloadAsync(GrafikRequestDto req);
    }
}
