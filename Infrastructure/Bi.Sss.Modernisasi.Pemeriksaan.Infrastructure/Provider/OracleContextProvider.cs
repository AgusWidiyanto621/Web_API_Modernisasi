using Bi.Sss.Modernisasi.EFRepository.Interfaces;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Provider
{
    public class OracleContextProvider : IEFContextProvider
    {
        private DbContext context;

        public OracleContextProvider(OracleDbContext oracleDbContext)
        {
            context = oracleDbContext;
        }

        public DbContext GetContext()
        {
            return context;
        }

        public DbContext Initiate()
        {
            throw new NotImplementedException();
        }
    }
}
