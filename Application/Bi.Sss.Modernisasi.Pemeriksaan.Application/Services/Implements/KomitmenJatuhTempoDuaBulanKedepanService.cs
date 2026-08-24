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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data.Entity;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Implements
{
    public class KomitmenJatuhTempoDuaBulanKedepanService : SharedService<KomitmenJatuhTempoDuaBulanKedepanEntity>, IKomitmenJatuhTempoDuaBulanKedepanService
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<KomitmenJatuhTempoDuaBulanKedepanService> _logger;
        private readonly IKomitmenJatuhTempoDuaBulanKedepanRepository _komitmenJatuhTempoDuaBulanKedepanRepository;
        private readonly ISimpleMapper _mapper;

        public KomitmenJatuhTempoDuaBulanKedepanService(ILogger<KomitmenJatuhTempoDuaBulanKedepanService> logger,
            IKomitmenJatuhTempoDuaBulanKedepanRepository komitmenJatuhTempoDuaBulanKedepanRepository,
            ISimpleMapper mapper) : base(komitmenJatuhTempoDuaBulanKedepanRepository, mapper)
        {
            _logger = logger;
            _komitmenJatuhTempoDuaBulanKedepanRepository = komitmenJatuhTempoDuaBulanKedepanRepository;
            _mapper = mapper;
        }

        #region SearchAsync
        public async Task<ResponseServiceModel<PagedResponse<KomitmenJatuhTempoDuaBulanKedepanDto>>> SearchAsync(KomitmenJatuhTempoDuaBulanKeDepanRequestDto req)
        {
            var response = new PagedResponse<KomitmenJatuhTempoDuaBulanKedepanDto>(
                items: new List<KomitmenJatuhTempoDuaBulanKedepanDto>(),
                totalRecords: 0,
                pageNumber: 0,
                pageSize: 0
            );

            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                // 1. Predikat Filter Khusus dalam 1 Expression
                Expression<Func<KomitmenJatuhTempoDuaBulanKedepanEntity, bool>> filter = x => true;

                if (req != null)
                {
                    if (!string.IsNullOrEmpty(req.JenisAuditee))
                    {
                        //filter = filter.And(x => x.Jenis.Contains(req.JenisAuditee));
                    }

                    if (!string.IsNullOrEmpty(req.Kategori))
                    {
                        //filter = filter.And(x => x.KategoriDetail.Contains(req.Kategori));
                    }
                }


                // 2. Panggil Static Extension Method GetPagedAsync
                var pagedData = await _komitmenJatuhTempoDuaBulanKedepanRepository.GetQueryable()
                    .GetPagedAsync(
                        filter: filter,
                        pageNumber: req?.PageNumber ?? 1,
                        pageSize: req?.PageSize ?? 10,
                        orderBy: q => q.OrderByDescending(x => x.CreatedDate)
                    );

                // 3. Mapping Entity ke DTO
                response = new PagedResponse<KomitmenJatuhTempoDuaBulanKedepanDto>(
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
        public async Task<ResponseServiceModel<List<KomitmenJatuhTempoDuaBulanKedepanDto>>> DownloadAsync(KomitmenJatuhTempoDuaBulanKeDepanRequestDto req)
        {
            var response = new List<KomitmenJatuhTempoDuaBulanKedepanDto>();
            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                // 1. Predikat Filter
                Expression<Func<KomitmenJatuhTempoDuaBulanKedepanEntity, bool>> filter = x => true;

                if (req != null)
                {
                    if (!string.IsNullOrEmpty(req.JenisAuditee))
                    {
                        //filter = filter.And(x => x.Jenis.Contains(req.JenisAuditee));
                    }

                    if (!string.IsNullOrEmpty(req.Kategori))
                    {
                        //filter = filter.And(x => x.KategoriDetail.Contains(req.Kategori));
                    }
                }

                // 2. Ambil seluruh data TANPA paging
                var data = await _komitmenJatuhTempoDuaBulanKedepanRepository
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
