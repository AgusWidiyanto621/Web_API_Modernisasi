using Bi.Sss.Modernisasi.EFRepository.Interfaces;
using Bi.Sss.Modernisasi.EFRepository.Services.BaseRepository;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using System.Runtime.CompilerServices;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Implements
{
    public class LogAplikasiRepository : BaseEFRepository<LogAplikasiEntity>, ILogAplikasiRepository
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<LogAplikasiEntity> _logger;
        private readonly IEFRepository<LogAplikasiEntity> _repository;
        private readonly IEFUnitOfWork _uow;

        public LogAplikasiRepository(IEFRepository<LogAplikasiEntity> repository, ILogger<LogAplikasiEntity> logger, IEFUnitOfWork uow) : base(repository, logger, uow)
        {
            _repository = repository;
            _uow = uow;
            _logger = logger;
        }
    }
}
