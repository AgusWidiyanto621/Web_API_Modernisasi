using Bi.Sss.Modernisasi.Library.Model.Dtos.EtlMetadata;
using Bi.Sss.Modernisasi.Library.Model.Etl;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bi.Sss.Modernisasi.Moneter.Application.Services.Interfaces
{
    public interface ISummaryULNService
    {
        Task<PagingMoneterResult> GetDataPaging(
            int pageNumber,
            int pageSize);

        Task<PagingMoneterPivotResult>
            GetDataPivotPaging(
                int pageNumber,
                int pageSize);

        Task<ResponseServiceModel<Bi.Sss.Modernisasi.Library.Model.Etl.DataGridPageResult>>
            GetDataGridAsync(
                Bi.Sss.Modernisasi.Library.Model.Etl.DataGridPageRequest request);

        Task<ResponseServiceModel<PivotDataResult>>
            GetPivotDataAsync(
                PivotDataRequest request);

        Task<ResponseServiceModel<MetaMappingDataResult>> GetMetaMappingDataAsync(
            MetaMappingDataRequest request);
    }
}
