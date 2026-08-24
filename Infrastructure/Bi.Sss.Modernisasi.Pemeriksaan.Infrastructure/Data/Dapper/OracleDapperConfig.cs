using Dapper;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Data.Dapper
{
    /// <summary>
    /// One-time Dapper configuration for Oracle compatibility.
    /// Call Register() at application startup and in test fixtures.
    /// SqlMapper type handlers are global/process-wide, so this is idempotent.
    /// </summary>
    public static class OracleDapperConfig
    {
        private static bool _registered = false;
        private static readonly object _lock = new object();

        public static void Register()
        {
            if (_registered) return;
            lock (_lock)
            {
                if (_registered) return;
                // Oracle does not support DbType.Guid – map Guid <-> string (VARCHAR2).
                SqlMapper.AddTypeHandler(new OracleGuidTypeHandler());
                _registered = true;
            }
        }
    }
}
