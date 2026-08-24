using Bi.Sss.Modernisasi.Library.Mappers;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Shared.Constant;
using Bi.Sss.Modernisasi.Library.Model.Messages.Request;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.SharedService;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.AdministrasiPemeriksaan.Response.JenisAuditee;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Implements
{
    public class JenisAuditeeService : SharedService<JenisAuditeeEntity>, IJenisAuditeeService
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<JenisAuditeeService> _logger;
        private readonly IJenisAuditeeRepository _jenisAuditeeRepository;
        private readonly ISimpleMapper _mapper;

        public JenisAuditeeService(ILogger<JenisAuditeeService> logger,
            IJenisAuditeeRepository jenisAuditeeRepository,
            ISimpleMapper mapper) : base(jenisAuditeeRepository, mapper)
        {
            _logger = logger;
            _jenisAuditeeRepository = jenisAuditeeRepository;
            _mapper = mapper;
        }

        #region SearchAsync
        public async Task<ResponseServiceModel<PagedResponse<JenisAuditeeDto>>> SearchAsync(PagedRequest req)
        {
            var response = new PagedResponse<JenisAuditeeDto>(
                items: new List<JenisAuditeeDto>(),
                totalRecords: 0,
                pageNumber: 0,
                pageSize: 0
            );

            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                // 1. Predikat Filter Khusus dalam 1 Expression
                Expression<Func<JenisAuditeeEntity, bool>> filter = x =>
                    req == null || string.IsNullOrEmpty(req.Search) || (
                        (!string.IsNullOrEmpty(x.NamaJenisAuditee) && x.NamaJenisAuditee.Contains(req.Search)) ||
                        (!string.IsNullOrEmpty(x.KodeJenisAuditee) && x.KodeJenisAuditee.Contains(req.Search)) ||
                        (!string.IsNullOrEmpty(x.CreatedBy) && x.CreatedBy.Contains(req.Search))
                    );

                // 2. Panggil Static Extension Method GetPagedAsync
                var pagedData = await _jenisAuditeeRepository.GetQueryable()
                    .GetPagedAsync(
                        filter: filter,
                        pageNumber: req?.PageNumber ?? 1,
                        pageSize: req?.PageSize ?? 10,
                        orderBy: q => q.OrderByDescending(x => x.CreatedDate)
                    );

                // 3. Mapping Entity ke DTO
                response = new PagedResponse<JenisAuditeeDto>(
                    items: pagedData.Items.Select(x => new JenisAuditeeDto
                    {
                        Id = x.Id,
                        KodeJenisAuditee = x.KodeJenisAuditee,
                        NamaJenisAuditee = x.NamaJenisAuditee,
                        CreatedDate = x.CreatedDate,
                        CreatedBy = x.CreatedBy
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
    }
}
