using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.RekapEksekutif.Request;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.RekapEksekutif.Response;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces
{
    public interface IRekapKomitmenTidakTerkaitIkuOnlineService
    {
        Task<ResponseServiceModel<PagedResponse<RekapKomitmenDto>>> SearchAsync(RekapKomitmenRequestDto req);
        Task<ResponseServiceModel<List<RekapKomitmenDto>>> DownloadAsync(RekapKomitmenRequestDto req);
    }
}
