using Bi.Sss.Modernisasi.Library.Mappers;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.SharedService;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using System.Runtime.CompilerServices;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Implements
{
    public class LogAplikasiService : SharedService<LogAplikasiEntity>, ILogAplikasiService
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<LogAplikasiService> _logger;
        private readonly ILogAplikasiRepository _logAplikasiRepository;
        private readonly ISimpleMapper _mapper;

        public LogAplikasiService(ILogger<LogAplikasiService> logger,
            ILogAplikasiRepository logAplikasiRepository, 
            ISimpleMapper mapper) : base(logAplikasiRepository, mapper)
        {
            _logger = logger;
            _logAplikasiRepository = logAplikasiRepository;
            _mapper = mapper;
        }
    }
}
