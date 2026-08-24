using Bi.Sss.Modernisasi.EFRepository.Extensions;
using Bi.Sss.Modernisasi.EFRepository.Services.BaseRepository;
using Bi.Sss.Modernisasi.EFRepository.Services.BaseService;
using Bi.Sss.Modernisasi.Library.Mappers;
using Bi.Sss.Modernisasi.Library.Model.Messages.Request;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.SharedService
{
    public class SharedService<T> : BaseEFService<T>, ISharedService<T> where T : class
    {
        private readonly IBaseEFRepository<T> _repository;
        private readonly ISimpleMapper _mapper;

        public SharedService(IBaseEFRepository<T> repository,
            ISimpleMapper mapper) : base(repository)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PagedResponse<TDto>> PagedResponseEntity<TDto>(PagedRequest request) where TDto : new()
        {
            var query = base.RetrieveQueryable();

            var pagedEntity = await query
                .AsQueryable()
                .ToPagedResponseAsync(request);

            var mappedData = _mapper.MapList<T, TDto>(pagedEntity.Items);

            return new PagedResponse<TDto>(
                mappedData,
                pagedEntity.TotalRecords,
                pagedEntity.PageNumber,
                pagedEntity.PageSize);
        }
    }
}
