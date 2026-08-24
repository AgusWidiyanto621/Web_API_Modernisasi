using Bi.Sss.Modernisasi.Library.Mappers;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Request;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Response;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.RekapEksekutif.Request;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.RekapEksekutif.Response;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Shared.Constant;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.MapToDtos;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.SharedService;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Implements;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using System.Data.Entity;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Implements
{
    public class RekapKomitmenTidakTerkaitIkuOnlineService : SharedService<RekapKomitmenTidakTerkaitIkuOnlineEntity>, IRekapKomitmenTidakTerkaitIkuOnlineService
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<RekapKomitmenTidakTerkaitIkuOnlineService> _logger;
        private readonly IRekapKomitmenTidakTerkaitIkuOnlineRepository _rekapKomitmenTidakTerkaitIkuOnlineRepository;
        private readonly ISimpleMapper _mapper;

        public RekapKomitmenTidakTerkaitIkuOnlineService(ILogger<RekapKomitmenTidakTerkaitIkuOnlineService> logger,
           IRekapKomitmenTidakTerkaitIkuOnlineRepository rekapKomitmenTidakTerkaitIkuOnlineRepository,
           ISimpleMapper mapper) : base(rekapKomitmenTidakTerkaitIkuOnlineRepository, mapper)
        {
            _logger = logger;
            _rekapKomitmenTidakTerkaitIkuOnlineRepository = rekapKomitmenTidakTerkaitIkuOnlineRepository;
            _mapper = mapper;
        }

        #region SearchAsync
        public async Task<ResponseServiceModel<PagedResponse<RekapKomitmenDto>>> SearchAsync(RekapKomitmenRequestDto req)
        {
            var response = new PagedResponse<RekapKomitmenDto>(
                items: new List<RekapKomitmenDto>(),
                totalRecords: 0,
                pageNumber: 0,
                pageSize: 0
            );

            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                // 1. Predikat Filter Khusus dalam 1 Expression
                Expression<Func<RekapKomitmenTidakTerkaitIkuOnlineEntity, bool>> filter = x => true;

                if (req != null)
                {
                    if (!string.IsNullOrEmpty(req.Search))
                    {
                        //filter = filter.And(x => x.NamaBidang.Contains(req.Search));
                    }

                    if (!req.PosisiAwal.HasValue && !req.PosisiAkhir.HasValue)
                    {
                        //filter = filter.And(x => x.CreatedDate >= req.PosisiAwal.Value && x.TanggalAkhir <= req.PosisiAkhir.Value);
                    }
                }

                // 2. Panggil Static Extension Method GetPagedAsync
                var pagedData = await _rekapKomitmenTidakTerkaitIkuOnlineRepository.GetQueryable()
                    .GetPagedAsync(
                        filter: filter,
                        pageNumber: req?.PageNumber ?? 1,
                        pageSize: req?.PageSize ?? 10,
                        orderBy: q => q.OrderByDescending(x => x.CreatedDate)
                    );

                // 3. Mapping Entity ke DTO
                response = new PagedResponse<RekapKomitmenDto>(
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
        public async Task<ResponseServiceModel<List<RekapKomitmenDto>>> DownloadAsync(RekapKomitmenRequestDto req)
        {
            var response = new List<RekapKomitmenDto>();
            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                // 1. Predikat Filter
                Expression<Func<RekapKomitmenTidakTerkaitIkuOnlineEntity, bool>> filter = x => true;

                if (req != null)
                {
                    if (!string.IsNullOrEmpty(req.Search))
                    {
                        //filter = filter.And(x => x.NamaBidang.Contains(req.Search));
                    }

                    if (!req.PosisiAwal.HasValue && !req.PosisiAkhir.HasValue)
                    {
                        //filter = filter.And(x => x.CreatedDate >= req.PosisiAwal.Value && x.TanggalAkhir <= req.PosisiAkhir.Value);
                    }
                }

                // 2. Ambil seluruh data TANPA paging
                var data = await _rekapKomitmenTidakTerkaitIkuOnlineRepository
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
