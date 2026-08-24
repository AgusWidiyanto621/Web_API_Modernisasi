using Bi.Sss.Modernisasi.EFRepository.Interfaces;
using Bi.Sss.Modernisasi.EFRepository.Services.BaseRepository;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using System.Runtime.CompilerServices;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Implements
{
    public class LogPenggunaRepository : BaseEFRepository<LogPenggunaEntity>, ILogPenggunaRepository
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<LogPenggunaEntity> _logger;
        private readonly IEFRepository<LogPenggunaEntity> _repository;
        private readonly IEFUnitOfWork _uow;

        public LogPenggunaRepository(IEFRepository<LogPenggunaEntity> repository, ILogger<LogPenggunaEntity> logger, IEFUnitOfWork uow) : base(repository, logger, uow)
        {
            _repository = repository;
            _uow = uow;
            _logger = logger;
        }
    }
}
