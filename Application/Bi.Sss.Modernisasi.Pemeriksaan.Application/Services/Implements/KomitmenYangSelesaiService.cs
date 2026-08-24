using Bi.Sss.Modernisasi.Library.Mappers;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Request;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Response;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Shared.Constant;
using Bi.Sss.Modernisasi.Library.Model.Messages.Request;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.MapToDtos;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.SharedService;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Implements
{
    public class KomitmenYangSelesaiService : SharedService<KomitmenYangSelesaiEntity>, IKomitmenYangSelesaiService
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<KomitmenYangSelesaiService> _logger;
        private readonly IKomitmenYangSelesaiRepository _komitmenYangSelesaiRepository;
        private readonly ISimpleMapper _mapper;

        public KomitmenYangSelesaiService(ILogger<KomitmenYangSelesaiService> logger,
            IKomitmenYangSelesaiRepository komitmenYangSelesaiRepository,
            ISimpleMapper mapper) : base(komitmenYangSelesaiRepository, mapper)
        {
            _logger = logger;
            _komitmenYangSelesaiRepository = komitmenYangSelesaiRepository;
            _mapper = mapper;
        }

        #region SearchAsync
        public async Task<ResponseServiceModel<PagedResponse<KomitmenYangTelahSelesaiDto>>> SearchAsync(KomitmenYangTelahSelesaiRequestDto req)
        {
            var response = new PagedResponse<KomitmenYangTelahSelesaiDto>(
                items: new List<KomitmenYangTelahSelesaiDto>(),
                totalRecords: 0,
                pageNumber: 0,
                pageSize: 0
            );

            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                // 1. Predikat Filter Khusus dalam 1 Expression

                Expression<Func<KomitmenYangSelesaiEntity, bool>> filter = x => true;

                if (req != null)
                {
                    if (!string.IsNullOrEmpty(req.JenisAuditee))
                    {
                        //filter = filter.And(x => x.Jenis.Contains(req.JenisAuditee));
                    }

                    if (!req.TanggalAwal.HasValue && !req.TanggalAkhir.HasValue)
                    {
                        //filter = filter.And(x => x.TanggalAwal >= req.TanggalAwal.Value && x.TanggalAkhir <= req.TanggalAkhir.Value);
                    }
                }

                // 2. Panggil Static Extension Method GetPagedAsync
                var pagedData = await _komitmenYangSelesaiRepository.GetQueryable()
                    .GetPagedAsync(
                        filter: filter,
                        pageNumber: req?.PageNumber ?? 1,
                        pageSize: req?.PageSize ?? 10,
                        orderBy: q => q.OrderByDescending(x => x.CreatedDate)
                    );

                // 3. Mapping Entity ke DTO
                response = new PagedResponse<KomitmenYangTelahSelesaiDto>(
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
        public async Task<ResponseServiceModel<List<KomitmenYangTelahSelesaiDto>>> DownloadAsync(KomitmenYangTelahSelesaiRequestDto req)
        {
            var response = new List<KomitmenYangTelahSelesaiDto>();
            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                // 1. Predikat Filter
                Expression<Func<KomitmenYangSelesaiEntity, bool>> filter = x => true;

                if (req != null)
                {
                    if (!string.IsNullOrEmpty(req.JenisAuditee))
                    {
                        //filter = filter.And(x => x.Jenis.Contains(req.JenisAuditee));
                    }

                    if (!req.TanggalAwal.HasValue && !req.TanggalAkhir.HasValue)
                    {
                        //filter = filter.And(x => x.TanggalAwal >= req.TanggalAwal.Value && x.TanggalAkhir <= req.TanggalAkhir.Value);
                    }
                }

                // 2. Ambil seluruh data TANPA paging
                var data = await _komitmenYangSelesaiRepository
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
