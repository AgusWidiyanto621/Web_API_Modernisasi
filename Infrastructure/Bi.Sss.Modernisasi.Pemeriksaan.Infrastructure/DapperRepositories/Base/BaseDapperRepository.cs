using System.Data;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Data.Dapper;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.DapperRepositories.Base
{
    public abstract class BaseDapperRepository<TEntity> : IBaseDapperRepository<TEntity> where TEntity : class
    {
        private readonly IDapperContext _context;

        protected BaseDapperRepository(IDapperContext context)
        {
            _context = context;
        }

        protected IDbConnection CreateConnection()
        {
            return _context.CreateConnection();
        }
    }
}
