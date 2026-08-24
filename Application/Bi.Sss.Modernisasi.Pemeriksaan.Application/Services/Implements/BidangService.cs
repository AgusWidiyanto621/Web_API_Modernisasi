using Bi.Sss.Modernisasi.Library.Mappers;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.AdministrasiPemeriksaan.Response.Bidang;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Shared.Constant;
using Bi.Sss.Modernisasi.Library.Model.Messages.Request;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.MapToDtos;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.SharedService;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Implements
{
    public class BidangService : SharedService<BidangEntity>, IBidangService
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<BidangService> _logger;
        private readonly IBidangRepository _bidangRepository;
        private readonly ISimpleMapper _mapper;
        private string kodeError = KodeErrorConstant.ERR002;

        public BidangService(ILogger<BidangService> logger,
            IBidangRepository bidangRepository,
            ISimpleMapper mapper) : base(bidangRepository, mapper)
        {
            _logger = logger;
            _bidangRepository = bidangRepository;
            _mapper = mapper;
        }

        #region SearchAsync
        public async Task<ResponseServiceModel<PagedResponse<BidangDto>>> SearchAsync(PagedRequest req)
        {
            var response = new PagedResponse<BidangDto>(
                items: new List<BidangDto>(),
                totalRecords: 0,
                pageNumber: 0,
                pageSize: 0
            );

            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                // 1. Predikat Filter Khusus dalam 1 Expression
                Expression<Func<BidangEntity, bool>> filter = x =>
                    req == null || string.IsNullOrEmpty(req.Search) || (
                        (!string.IsNullOrEmpty(x.NamaBidang) && x.NamaBidang.Contains(req.Search)) ||
                        (!string.IsNullOrEmpty(x.KodeBidang) && x.KodeBidang.Contains(req.Search)) ||
                        (!string.IsNullOrEmpty(x.CreatedBy) && x.CreatedBy.Contains(req.Search))
                    );

                // 2. Panggil Static Extension Method GetPagedAsync
                var pagedData = await _bidangRepository.GetQueryable()
                    .GetPagedAsync(
                        filter: filter,
                        pageNumber: req?.PageNumber ?? 1,
                        pageSize: req?.PageSize ?? 10,
                        orderBy: q => q.OrderByDescending(x => x.CreatedDate)
                    );

                // 3. Mapping Entity ke DTO
                response = new PagedResponse<BidangDto>(
                    items: pagedData.Items.Select(x => new BidangDto
                    {
                        Id = x.Id,
                        KodeBidang = x.KodeBidang,
                        NamaBidang = x.NamaBidang,
                        StatusAktif = x.StatusAktif,
                        CreatedDate = x.CreatedDate,
                        CreatedBy = x.CreatedBy,
                        ModifiedDate = x.ModifiedDate,
                        ModifiedBy = x.ModifiedBy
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

        #region GetByIdAsync
        public async Task<ResponseServiceModel<BidangDto>> GetByIdAsync(Guid id)
        {
            BidangDto bidangDto = new();

            try
            {
                var entity = await _bidangRepository.GetQueryable().Where(x => x.Id == id).FirstOrDefaultAsync();

                if (entity == null)
                {
                    kodeError = KodeErrorConstant.ERR001;
                    return ResponseServiceFactory.SetResponseService(kodeError, bidangDto);
                }

                bidangDto = EntityDtoMapper.ToDto(entity);

                kodeError = KodeErrorConstant.SUCCESS;
            }
            catch (Exception ex)
            {
                kodeError = KodeErrorConstant.ERR500;
                _logger.LogError(ex, "{ClassName}-{Method}", GetType().Name, GetActualAsyncMethodName());
            }

            return ResponseServiceFactory.SetResponseService(kodeError, bidangDto);
        }
        #endregion

        #region UpdateAsync
        public async Task<ResponseServiceModel<BidangDto>> UpdateAsync(BidangDto bidangDto)
        {
            try
            {
                var entity = await _bidangRepository.Retrieve(x => x.Id == bidangDto.Id);

                if (entity == null)
                {
                    kodeError = KodeErrorConstant.ERR001;
                    return ResponseServiceFactory.SetResponseService(kodeError, bidangDto);
                }

                var data = EntityDtoMapper.ToEntity(bidangDto);
                await _bidangRepository.Update(data);

                kodeError = KodeErrorConstant.DAT6002;
            }
            catch (Exception ex)
            {
                kodeError = KodeErrorConstant.ERR500;
                _logger.LogError(ex, "{ClassName}-{Method}", GetType().Name, GetActualAsyncMethodName());
            }

            return ResponseServiceFactory.SetResponseService(kodeError, bidangDto);
        }
        #endregion
    }
}
