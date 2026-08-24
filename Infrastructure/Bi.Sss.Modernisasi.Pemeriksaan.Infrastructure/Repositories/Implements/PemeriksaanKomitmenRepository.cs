using Bi.Sss.Modernisasi.EFRepository.Interfaces;
using Bi.Sss.Modernisasi.EFRepository.Services.BaseRepository;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Logging;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Implements
{
    public class PemeriksaanKomitmenRepository : BaseEFRepository<PemeriksaanKomitmenEntity>, IPemeriksaanKomitmenRepository
    {
        public PemeriksaanKomitmenRepository(
            IEFRepository<PemeriksaanKomitmenEntity> repository,
            ILogger<PemeriksaanKomitmenEntity> logger,
            IEFUnitOfWork uow) : base(repository, logger, uow)
        {
        }
    }
}
