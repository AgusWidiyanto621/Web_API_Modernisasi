using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Data.Dapper
{
    public class DapperContext : IDapperContext
    {
        private readonly string _connectionString;

        public DapperContext(string connectionString)
        {
            _connectionString = connectionString;
            // Register Oracle-specific Dapper type handlers (e.g. Guid -> string).
            // SqlMapper handlers are process-wide; this call is idempotent.
            OracleDapperConfig.Register();
        }

        public IDbConnection CreateConnection()
        {
            return new OracleConnection(_connectionString);
        }
    }
}
