using Bi.Sss.Modernisasi.Library.Mappers;
using Microsoft.Extensions.Logging;
using System.Runtime.CompilerServices;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.SharedService;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Interfaces;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Implements
{
    public class LogPenggunaService : SharedService<LogPenggunaEntity>, ILogPenggunaService
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<LogPenggunaService> _logger;
        private readonly ILogPenggunaRepository _logPenggunaRepository;
        private readonly ISimpleMapper _mapper;

        public LogPenggunaService(ILogger<LogPenggunaService> logger,
            ILogPenggunaRepository logPenggunaRepository,
            ISimpleMapper mapper) : base(logPenggunaRepository, mapper)
        {
            _logger = logger;
            _logPenggunaRepository = logPenggunaRepository;
            _mapper = mapper;
        }
    }
}
