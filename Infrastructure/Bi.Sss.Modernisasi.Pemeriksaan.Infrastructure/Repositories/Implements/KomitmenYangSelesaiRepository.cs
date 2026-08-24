using Bi.Sss.Modernisasi.EFRepository.Interfaces;
using Bi.Sss.Modernisasi.EFRepository.Services.BaseRepository;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Implements
{
    public class KomitmenYangSelesaiRepository : BaseEFRepository<KomitmenYangSelesaiEntity>, IKomitmenYangSelesaiRepository
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<KomitmenYangSelesaiEntity> _logger;
        private readonly IEFRepository<KomitmenYangSelesaiEntity> _repository;
        private readonly IEFUnitOfWork _uow;

        public KomitmenYangSelesaiRepository(IEFRepository<KomitmenYangSelesaiEntity> repository, ILogger<KomitmenYangSelesaiEntity> logger, IEFUnitOfWork uow) : base(repository, logger, uow)
        {
            _repository = repository;
            _uow = uow;
            _logger = logger;
        }
    }
}
