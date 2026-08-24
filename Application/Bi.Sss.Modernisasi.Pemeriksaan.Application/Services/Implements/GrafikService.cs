using Bi.Sss.Modernisasi.Library.Mappers;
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
    public class GrafikService : SharedService<GrafikEntity>, IGrafikService
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<GrafikService> _logger;
        private readonly IGrafikRepository _grafikRepository;
        private readonly ISimpleMapper _mapper;

        public GrafikService(ILogger<GrafikService> logger,
            IGrafikRepository grafikRepository,
            ISimpleMapper mapper) : base(grafikRepository, mapper)
        {
            _logger = logger;
            _grafikRepository = grafikRepository;
            _mapper = mapper;
        }

        #region SearchAsync
        public async Task<ResponseServiceModel<PagedResponse<GrafikDto>>> SearchAsync(GrafikRequestDto req)
        {
            var response = new PagedResponse<GrafikDto>(
                items: new List<GrafikDto>(),
                totalRecords: 0,
                pageNumber: 0,
                pageSize: 0
            );

            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                // 1. Predikat Filter Khusus dalam 1 Expression
                Expression<Func<GrafikEntity, bool>> filter = x =>
                    req == null || (
                        (string.IsNullOrEmpty(req.Bulan) || x.Bulan.Contains(req.Bulan))
                    );

                // 2. Panggil Static Extension Method GetPagedAsync
                var pagedData = await _grafikRepository.GetQueryable()
                    .GetPagedAsync(
                        filter: filter,
                        pageNumber: req?.PageNumber ?? 1,
                        pageSize: req?.PageSize ?? 10,
                        orderBy: q => q.OrderByDescending(x => x.CreatedDate)
                    );

                // 3. Mapping Entity ke DTO
                response = new PagedResponse<GrafikDto>(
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
        public async Task<ResponseServiceModel<List<GrafikDto>>> DownloadAsync(GrafikRequestDto req)
        {
            var response = new List<GrafikDto>();
            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                // 1. Predikat Filter
                Expression<Func<GrafikEntity, bool>> filter = x =>
                    req == null || (
                        (string.IsNullOrEmpty(req.Bulan) || x.Bulan.Contains(req.Bulan))
                    );

                // 2. Ambil seluruh data TANPA paging
                var data = await _grafikRepository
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
