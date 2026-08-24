
using Bi.Sss.Modernisasi.Library.Mappers;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.AdministrasiPemeriksaan.Request.ObjekPemeriksaan;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.AdministrasiPemeriksaan.Response.ObjekPemeriksaan;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Shared.Constant;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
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
    public class ObjekPemeriksaanService : SharedService<ObjekPemeriksaanEntity>, IObjekPemeriksaanService
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<ObjekPemeriksaanService> _logger;
        private readonly IObjekPemeriksaanRepository _objekPemeriksaanRepository;
        private readonly ISimpleMapper _mapper;

        public ObjekPemeriksaanService(ILogger<ObjekPemeriksaanService> logger,
            IObjekPemeriksaanRepository objekPemeriksaanRepository,
            ISimpleMapper mapper) : base(objekPemeriksaanRepository, mapper)
        {
            _logger = logger;
            _objekPemeriksaanRepository = objekPemeriksaanRepository;
            _mapper = mapper;
        }

        #region SearchAsync
        public async Task<ResponseServiceModel<PagedResponse<ObjekPemeriksaanDto>>> SearchAsync(ObjekPemeriksaanRequestDto req)
        {
            var response = new PagedResponse<ObjekPemeriksaanDto>(
                items: new List<ObjekPemeriksaanDto>(),
                totalRecords: 0,
                pageNumber: 0,
                pageSize: 0
            );

            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                // 1. Predikat Filter
                Expression<Func<ObjekPemeriksaanEntity, bool>> filter = x =>
                    req == null || (
                        string.IsNullOrEmpty(req.NamaObjekPemeriksaan) || x.NamaObjekPemeriksaan.Contains(req.NamaObjekPemeriksaan)
                    );

                // 2. Query dengan Include Navigation Property
                var query = _objekPemeriksaanRepository.GetQueryable()
                    .Include(x => x.IdBidangNavigation);

                // 3. Ambil paged data
                var pagedData = await query.GetPagedAsync(
                    filter: filter,
                    pageNumber: req?.PageNumber ?? 1,
                    pageSize: req?.PageSize ?? 10,
                    orderBy: q => q.OrderByDescending(x => x.CreatedDate)
                );

                // 4. Mapping Direct Inline Projection (Bebas dari Error Mapper)
                response = new PagedResponse<ObjekPemeriksaanDto>(
                    items: pagedData.Items.Select(x => new ObjekPemeriksaanDto
                    {
                        Id = x.Id,
                        IdBidang = x.IdBidang,
                        NamaBidang = x.IdBidangNavigation?.NamaBidang,
                        NamaObjekPemeriksaan = x.NamaObjekPemeriksaan,
                        StatusAktif = x.StatusAktif,

                        // BaseEntity Properties
                        StatusData = x.StatusData,
                        StatusApproval = x.StatusApproval,
                        CreatedDate = x.CreatedDate,
                        CreatedBy = x.CreatedBy,
                        ModifiedDate = x.ModifiedDate,
                        ModifiedBy = x.ModifiedBy,
                        ApprovedDate = x.ApprovedDate,
                        ApprovedBy = x.ApprovedBy
                    }).ToList(),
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
        public async Task<ResponseServiceModel<List<ObjekPemeriksaanDto>>> DownloadAsync(ObjekPemeriksaanRequestDto req)
        {
            var response = new List<ObjekPemeriksaanDto>();
            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                // 1. Predikat Filter
                Expression<Func<ObjekPemeriksaanEntity, bool>> filter = x =>
                    req == null || (
                        string.IsNullOrEmpty(req.NamaObjekPemeriksaan) || x.NamaObjekPemeriksaan.Contains(req.NamaObjekPemeriksaan)
                    );

                // 2. Query Seluruh Data
                var data = await _objekPemeriksaanRepository
                    .GetQueryable()
                    .Include(x => x.IdBidangNavigation)
                    .Where(filter)
                    .OrderByDescending(x => x.CreatedDate)
                    .ToListAsync();

                // 3. Mapping Direct Inline Projection
                response = data.Select(x => new ObjekPemeriksaanDto
                {
                    Id = x.Id,
                    IdBidang = x.IdBidang,
                    NamaBidang = x.IdBidangNavigation?.NamaBidang,
                    NamaObjekPemeriksaan = x.NamaObjekPemeriksaan,
                    StatusAktif = x.StatusAktif,

                    // BaseEntity Properties
                    StatusData = x.StatusData,
                    StatusApproval = x.StatusApproval,
                    CreatedDate = x.CreatedDate,
                    CreatedBy = x.CreatedBy,
                    ModifiedDate = x.ModifiedDate,
                    ModifiedBy = x.ModifiedBy,
                    ApprovedDate = x.ApprovedDate,
                    ApprovedBy = x.ApprovedBy
                }).ToList();
            }
            catch (Exception ex)
            {
                kodeError = KodeErrorConstant.ERR500;
                _logger.LogError(ex, "{ClassName}-{Method}", GetType().Name, GetActualAsyncMethodName());
            }

            return ResponseServiceFactory.SetResponseService(kodeError, response);
        }
        #endregion

        #region InsertAsync
        public async Task<ResponseServiceModel<ObjekPemeriksaanDto>> InsertAsync(ObjekPemeriksaanDto req)
        {
            var response = new ObjekPemeriksaanDto();
            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                if (req == null)
                {
                    return ResponseServiceFactory.SetResponseService<ObjekPemeriksaanDto>(
                        KodeErrorConstant.ERR500, null, "Data permintaan tidak boleh kosong.");
                }

                // 1. Mapping DTO ke Entity Baru
                var entity = new ObjekPemeriksaanEntity
                {
                    IdBidang = req.IdBidang,
                    NamaObjekPemeriksaan = req.NamaObjekPemeriksaan,
                    StatusAktif = req.StatusAktif ?? true,

                    // BaseEntity Properties
                    StatusData = req.StatusData,
                    StatusApproval = req.StatusApproval,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = req.CreatedBy 
                };

                // 2. Eksekusi AddOrUpdate berdasarkan kriteria entitas baru (misal: ID == 0 atau pencarian unik)
                await _objekPemeriksaanRepository.AddOrUpdateAsync(entity, x => x.Id == null);

                // 3. Re-fetch dengan Navigation Property untuk mapping output DTO
                var createdEntity = await _objekPemeriksaanRepository.GetQueryable()
                    .Include(x => x.IdBidangNavigation)
                    .FirstOrDefaultAsync(x => x.Id == entity.Id);

                var target = createdEntity ?? entity;

                // 4. Mapping Direct Inline Projection
                response = new ObjekPemeriksaanDto
                {
                    Id = target.Id,
                    IdBidang = target.IdBidang,
                    NamaBidang = target.IdBidangNavigation?.NamaBidang,
                    NamaObjekPemeriksaan = target.NamaObjekPemeriksaan,
                    StatusAktif = target.StatusAktif,

                    // BaseEntity Properties
                    StatusData = target.StatusData,
                    StatusApproval = target.StatusApproval,
                    CreatedDate = target.CreatedDate,
                    CreatedBy = target.CreatedBy,
                    ModifiedDate = target.ModifiedDate,
                    ModifiedBy = target.ModifiedBy,
                    ApprovedDate = target.ApprovedDate,
                    ApprovedBy = target.ApprovedBy
                };
            }
            catch (Exception ex)
            {
                kodeError = KodeErrorConstant.ERR500;
                _logger.LogError(ex, "{ClassName}-{Method}", GetType().Name, GetActualAsyncMethodName());
            }

            return ResponseServiceFactory.SetResponseService(kodeError, response);
        }
        #endregion

        #region UpdateAsync
        public async Task<ResponseServiceModel<ObjekPemeriksaanDto>> UpdateAsync(ObjekPemeriksaanDto req)
        {
            var response = new ObjekPemeriksaanDto();
            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                if (req == null)
                {
                    return ResponseServiceFactory.SetResponseService<ObjekPemeriksaanDto>(
                        KodeErrorConstant.ERR500, null, "ID tidak valid.");
                }

                // 1. Cari data eksis untuk mempertahankan data pembuat (CreatedDate & CreatedBy)
                var existingEntity = await _objekPemeriksaanRepository.GetQueryable()
                    .FirstOrDefaultAsync(x => x.Id == req.Id);

                if (existingEntity == null)
                {
                    return ResponseServiceFactory.SetResponseService<ObjekPemeriksaanDto>(
                        KodeErrorConstant.ERR500, null, "Data Objek Pemeriksaan tidak ditemukan.");
                }

                // 2. Update field pada entity eksis
                existingEntity.IdBidang = req.IdBidang;
                existingEntity.NamaObjekPemeriksaan = req.NamaObjekPemeriksaan;
                if (req.StatusAktif.HasValue) existingEntity.StatusAktif = req.StatusAktif.Value;

                // Audit Properties
                existingEntity.StatusData = req.StatusData;
                existingEntity.StatusApproval = req.StatusApproval;
                existingEntity.ModifiedDate = DateTime.UtcNow;
                existingEntity.ModifiedBy = req.ModifiedBy ?? "System";

                // 3. Eksekusi AddOrUpdate dengan Predicate berdasarkan ID
                await _objekPemeriksaanRepository.AddOrUpdateAsync(existingEntity, x => x.Id == req.Id);

                // 4. Re-fetch dengan Navigation Property untuk respon
                var updatedEntity = await _objekPemeriksaanRepository.GetQueryable()
                    .Include(x => x.IdBidangNavigation)
                    .FirstOrDefaultAsync(x => x.Id == req.Id);

                var target = updatedEntity ?? existingEntity;

                // 5. Mapping Direct Inline Projection
                response = new ObjekPemeriksaanDto
                {
                    Id = target.Id,
                    IdBidang = target.IdBidang,
                    NamaBidang = target.IdBidangNavigation?.NamaBidang,
                    NamaObjekPemeriksaan = target.NamaObjekPemeriksaan,
                    StatusAktif = target.StatusAktif,

                    // BaseEntity Properties
                    StatusData = target.StatusData,
                    StatusApproval = target.StatusApproval,
                    CreatedDate = target.CreatedDate,
                    CreatedBy = target.CreatedBy,
                    ModifiedDate = target.ModifiedDate,
                    ModifiedBy = target.ModifiedBy,
                    ApprovedDate = target.ApprovedDate,
                    ApprovedBy = target.ApprovedBy
                };
            }
            catch (Exception ex)
            {
                kodeError = KodeErrorConstant.ERR500;
                _logger.LogError(ex, "{ClassName}-{Method}", GetType().Name, GetActualAsyncMethodName());
            }

            return ResponseServiceFactory.SetResponseService(kodeError, response);
        }
        #endregion

    }
}
