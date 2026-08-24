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
    public class JenisAuditeeRepository : BaseEFRepository<JenisAuditeeEntity>, IJenisAuditeeRepository
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<JenisAuditeeEntity> _logger;
        private readonly IEFRepository<JenisAuditeeEntity> _repository;
        private readonly IEFUnitOfWork _uow;

        public JenisAuditeeRepository(IEFRepository<JenisAuditeeEntity> repository, ILogger<JenisAuditeeEntity> logger, IEFUnitOfWork uow) : base(repository, logger, uow)
        {
            _repository = repository;
            _uow = uow;
            _logger = logger;
        }
    }
}
