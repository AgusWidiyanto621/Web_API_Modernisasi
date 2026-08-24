using Bi.Sss.Modernisasi.EFRepository.Interfaces;
using Bi.Sss.Modernisasi.EFRepository.Services.BaseRepository;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Logging;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Implements
{
    public class KomitmenYangSelesaiDitindaklanjutiKpwdnRepository : BaseEFRepository<KomitmenYangSelesaiDitindaklanjutiKpwdnEntity>, IKomitmenYangSelesaiDitindaklanjutiKpwdnRepository
    {
        public KomitmenYangSelesaiDitindaklanjutiKpwdnRepository(
            IEFRepository<KomitmenYangSelesaiDitindaklanjutiKpwdnEntity> repository,
            ILogger<KomitmenYangSelesaiDitindaklanjutiKpwdnEntity> logger,
            IEFUnitOfWork uow) : base(repository, logger, uow)
        {
        }
    }
}
