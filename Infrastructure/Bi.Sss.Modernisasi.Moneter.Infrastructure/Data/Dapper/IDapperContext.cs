using System.Data;

namespace Bi.Sss.Modernisasi.Moneter.Infrastructure.Data.Dapper
{
    public interface IDapperContext
    {
        IDbConnection CreateConnection();
    }
}
