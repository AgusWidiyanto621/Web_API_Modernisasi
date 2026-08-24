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
    public class PemeriksaanSelesaiKpwdnRepository : BaseEFRepository<PemeriksaanSelesaiKpwdnEntity>, IPemeriksaanSelesaiKpwdnRepository
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<PemeriksaanSelesaiKpwdnEntity> _logger;
        private readonly IEFRepository<PemeriksaanSelesaiKpwdnEntity> _repository;
        private readonly IEFUnitOfWork _uow;

        public PemeriksaanSelesaiKpwdnRepository(IEFRepository<PemeriksaanSelesaiKpwdnEntity> repository, ILogger<PemeriksaanSelesaiKpwdnEntity> logger, IEFUnitOfWork uow) : base(repository, logger, uow)
        {
            _repository = repository;
            _uow = uow;
            _logger = logger;
        }
    }
}
