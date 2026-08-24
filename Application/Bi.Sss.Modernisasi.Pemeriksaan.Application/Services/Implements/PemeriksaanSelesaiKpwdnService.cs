using Bi.Sss.Modernisasi.Library.Mappers;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Request;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Response;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Shared.Constant;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.MapToDtos;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.SharedService;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using System.Data.Entity;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Implements
{
    public class PemeriksaanSelesaiKpwdnService : SharedService<PemeriksaanSelesaiKpwdnEntity>, IPemeriksaanSelesaiKpwdnService
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<PemeriksaanSelesaiKpwdnService> _logger;
        private readonly IPemeriksaanSelesaiKpwdnRepository _pemeriksaanSelesaiKpwdnRepository;
        private readonly ISimpleMapper _mapper;

        public PemeriksaanSelesaiKpwdnService(ILogger<PemeriksaanSelesaiKpwdnService> logger,
            IPemeriksaanSelesaiKpwdnRepository pemeriksaanSelesaiKpwdnRepository,
            ISimpleMapper mapper) : base(pemeriksaanSelesaiKpwdnRepository, mapper)
        {
            _logger = logger;
            _pemeriksaanSelesaiKpwdnRepository = pemeriksaanSelesaiKpwdnRepository;
            _mapper = mapper;
        }

        #region SearchAsync
        public async Task<ResponseServiceModel<PagedResponse<PemeriksaanSelesaiKpwdnDto>>> SearchAsync(PemeriksaanSelesaiKpwdnRequestDto req)
        {
            var response = new PagedResponse<PemeriksaanSelesaiKpwdnDto>(
                items: new List<PemeriksaanSelesaiKpwdnDto>(),
                totalRecords: 0,
                pageNumber: 0,
                pageSize: 0
            );

            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                // 1. Predikat Filter Khusus dalam 1 Expression

                Expression<Func<PemeriksaanSelesaiKpwdnEntity, bool>> filter = x => true;

                if (req != null)
                {
                   
                    if (!req.TanggalAwal.HasValue && !req.TanggalAkhir.HasValue)
                    {
                        //filter = filter.And(x => x.TanggalAwal >= req.TanggalAwal.Value && x.TanggalAkhir <= req.TanggalAkhir.Value);
                    }
                }

                // 2. Panggil Static Extension Method GetPagedAsync
                var pagedData = await _pemeriksaanSelesaiKpwdnRepository.GetQueryable()
                    .GetPagedAsync(
                        filter: filter,
                        pageNumber: req?.PageNumber ?? 1,
                        pageSize: req?.PageSize ?? 10,
                        orderBy: q => q.OrderByDescending(x => x.CreatedDate)
                    );

                // 3. Mapping Entity ke DTO
                response = new PagedResponse<PemeriksaanSelesaiKpwdnDto>(
                    items: pagedData.Items.Select(EntityDtoMapper.ToDto).ToList(),
                    totalRecords: pagedData.TotalRecords,
                    pageNumber: pagedData.PageNumber,
                    pageSize: pagedData.PageSize
                );
            }
            catch (Exception ex)
            {
                kodeError = KodeErrorConstant.ERR500;
                _logger.LogError(ex, "{ClassName}-{Method}", GetType().Name, GetActualAsyncMethodName());
            }

            return ResponseServiceFactory.SetResponseService(kodeError, response);
        }
        #endregion

        #region DownloadAsync
        public async Task<ResponseServiceModel<List<PemeriksaanSelesaiKpwdnDto>>> DownloadAsync(PemeriksaanSelesaiKpwdnRequestDto req)
        {
            var response = new List<PemeriksaanSelesaiKpwdnDto>();
            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                // 1. Predikat Filter
                Expression<Func<PemeriksaanSelesaiKpwdnEntity, bool>> filter = x => true;

                if (req != null)
                {

                    if (!req.TanggalAwal.HasValue && !req.TanggalAkhir.HasValue)
                    {
                        //filter = filter.And(x => x.TanggalAwal >= req.TanggalAwal.Value && x.TanggalAkhir <= req.TanggalAkhir.Value);
                    }
                }

                // 2. Ambil seluruh data TANPA paging
                var data = await _pemeriksaanSelesaiKpwdnRepository
                    .GetQueryable()
                    .Where(filter)
                    .OrderByDescending(x => x.CreatedDate)
                    .ToListAsync();

                // 3. Mapping Entity ke DTO
                response = data
                    .Select(EntityDtoMapper.ToDto)
                    .ToList();
            }
            catch (Exception ex)
            {
                kodeError = KodeErrorConstant.ERR500;

                _logger.LogError(
                    ex,
                    "{ClassName}-{Method}",
                    GetType().Name,
                    GetActualAsyncMethodName());
            }

            return ResponseServiceFactory.SetResponseService(
                kodeError,
                response);
        }
        #endregion

    }
}
