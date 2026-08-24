using Bi.Sss.Modernisasi.EFRepository.Interfaces;
using Bi.Sss.Modernisasi.Moneter.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Bi.Sss.Modernisasi.Moneter.Infrastructure.Provider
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
