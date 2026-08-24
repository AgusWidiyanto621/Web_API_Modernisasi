using Bi.Sss.Modernisasi.Library.Mappers;
using Microsoft.Extensions.Logging;
using System.Runtime.CompilerServices;
using Bi.Sss.Modernisasi.Moneter.Application.SharedService;
using Bi.Sss.Modernisasi.Moneter.Domain.Entities;
using Bi.Sss.Modernisasi.Moneter.Infrastructure.Repositories.Interfaces;
using Bi.Sss.Modernisasi.Moneter.Application.Interfaces;

namespace Bi.Sss.Modernisasi.Moneter.Application.Services.Implements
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
