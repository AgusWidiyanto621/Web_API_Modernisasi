using Bi.Sss.Modernisasi.EFRepository.Interfaces;
using Bi.Sss.Modernisasi.EFRepository.Services.BaseRepository;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using System.Runtime.CompilerServices;


namespace Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Implements
{
    public class PemeriksaanBelumSelesaiRepository : BaseEFRepository<PemeriksaanBelumSelesaiEntity>, IPemeriksaanBelumSelesaiRepository
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<PemeriksaanBelumSelesaiEntity> _logger;
        private readonly IEFRepository<PemeriksaanBelumSelesaiEntity> _repository;
        private readonly IEFUnitOfWork _uow;

        public PemeriksaanBelumSelesaiRepository(IEFRepository<PemeriksaanBelumSelesaiEntity> repository, ILogger<PemeriksaanBelumSelesaiEntity> logger, IEFUnitOfWork uow) : base(repository, logger, uow)
        {
            _repository = repository;
            _uow = uow;
            _logger = logger;
        }
    }
}
