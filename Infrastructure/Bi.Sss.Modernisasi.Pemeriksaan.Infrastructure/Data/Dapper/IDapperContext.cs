using System.Data;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Data.Dapper
{
    public interface IDapperContext
    {
        IDbConnection CreateConnection();
    }
}
