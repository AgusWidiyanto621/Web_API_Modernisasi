
using Bi.Sss.Modernisasi.Library.Mappers;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Administration.Request.Auditee;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.AdministrasiPemeriksaan.Response.Auditee;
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
    public class AuditeeService : SharedService<AuditeeEntity>, IAuditeeService
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<AuditeeService> _logger;
        private readonly IAuditeeRepository _auditeeRepository;
        private readonly ISimpleMapper _mapper;
        private string kodeError = KodeErrorConstant.ERR002;

        public AuditeeService(ILogger<AuditeeService> logger,
            IAuditeeRepository auditeeRepository,
            ISimpleMapper mapper) : base(auditeeRepository, mapper)
        {
            _logger = logger;
            _auditeeRepository = auditeeRepository;
            _mapper = mapper;
        }

        #region SearchAsync
        public async Task<ResponseServiceModel<PagedResponse<AuditeeDto>>> SearchAsync(AuditeeRequestDto req)
        {
            var response = new PagedResponse<AuditeeDto>(
                items: new List<AuditeeDto>(),
                totalRecords: 0,
                pageNumber: 0,
                pageSize: 0
            );

            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                // 1. Predikat Filter Khusus dalam 1 Expression
                Expression<Func<AuditeeEntity, bool>> filter = x =>
                    req == null || string.IsNullOrEmpty(req.Search) || (
                        (!string.IsNullOrEmpty(x.NamaAuditee) && x.NamaAuditee.Contains(req.Search)) ||
                        (!string.IsNullOrEmpty(x.CreatedBy) && x.CreatedBy.Contains(req.Search))
                    );

                // 2. Panggil Static Extension Method GetPagedAsync
                var pagedData = await _auditeeRepository.GetQueryable()
                    .GetPagedAsync(
                        filter: filter,
                        pageNumber: req?.PageNumber ?? 1,
                        pageSize: req?.PageSize ?? 10,
                        orderBy: q => q.OrderByDescending(x => x.CreatedDate)
                    );

                // 3. Mapping Entity ke DTO menggunakan extension method
                response = new PagedResponse<AuditeeDto>(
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
        public async Task<ResponseServiceModel<List<AuditeeDto>>> DownloadAsync(AuditeeRequestDto req)
        {
            var response = new List<AuditeeDto>();
            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                // 1. Predikat Filter
                Expression<Func<AuditeeEntity, bool>> filter = x =>
                    req == null || string.IsNullOrEmpty(req.Search) || (
                        (!string.IsNullOrEmpty(x.NamaAuditee) && x.NamaAuditee.Contains(req.Search)) ||
                        (!string.IsNullOrEmpty(x.CreatedBy) && x.CreatedBy.Contains(req.Search))
                    );

                // 2. Ambil seluruh data TANPA paging
                var data = await _auditeeRepository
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
                _logger.LogError(ex, "{ClassName}-{Method}", GetType().Name, GetActualAsyncMethodName());
            }

            return ResponseServiceFactory.SetResponseService(kodeError, response);
        }
        #endregion

        #region GetByIdAsync
        public async Task<ResponseServiceModel<AuditeeDto>> GetByIdAsync(Guid id)
        {
            AuditeeDto auditeeDto = new();
            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                var entity = await _auditeeRepository.GetQueryable().Where(x => x.Id == id).FirstOrDefaultAsync();
                if (entity == null)
                {
                    kodeError = KodeErrorConstant.ERR001;
                    return ResponseServiceFactory.SetResponseService(kodeError, auditeeDto);
                }

                auditeeDto = EntityDtoMapper.ToDto(entity);
            }
            catch (Exception ex)
            {
                kodeError = KodeErrorConstant.ERR500;
                _logger.LogError(ex, "{ClassName}-{Method}", GetType().Name, GetActualAsyncMethodName());
            }

            return ResponseServiceFactory.SetResponseService(kodeError, auditeeDto);
        }
        #endregion

        #region UpdateAsync
        public async Task<ResponseServiceModel<AuditeeDto>> UpdateAsync(AuditeeDto auditeeDto)
        {
            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                var entity = await _auditeeRepository.Retrieve(x => x.Id == auditeeDto.Id);
                if (entity == null)
                {
                    kodeError = KodeErrorConstant.ERR001;
                    return ResponseServiceFactory.SetResponseService(kodeError, auditeeDto);
                }

                var data = EntityDtoMapper.ToEntity(auditeeDto);
                await _auditeeRepository.Update(data);

                kodeError = KodeErrorConstant.DAT6002;
            }
            catch (Exception ex)
            {
                kodeError = KodeErrorConstant.ERR500;
                _logger.LogError(ex, "{ClassName}-{Method}", GetType().Name, GetActualAsyncMethodName());
            }

            return ResponseServiceFactory.SetResponseService(kodeError, auditeeDto);
        }
        #endregion
    }
}
