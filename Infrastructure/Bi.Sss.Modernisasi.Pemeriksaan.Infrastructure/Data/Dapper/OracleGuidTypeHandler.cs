using Dapper;
using System.Data;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Data.Dapper
{
    /// <summary>
    /// Dapper type handler that converts Guid to/from string for Oracle.
    /// Oracle does not support DbType.Guid; GUIDs are stored as VARCHAR2/CHAR.
    /// Register once at startup via OracleDapperConfig.Register().
    /// </summary>
    public class OracleGuidTypeHandler : SqlMapper.TypeHandler<Guid>
    {
        public override void SetValue(IDbDataParameter parameter, Guid value)
        {
            parameter.DbType = DbType.String;
            parameter.Value = value.ToString("N").ToUpperInvariant();
        }

        public override Guid Parse(object value)
        {
            return value switch
            {
                Guid g => g,
                string s => Guid.Parse(s),
                // Oracle returns VARCHAR2/CHAR as raw ASCII byte[] via ODP.NET.
                // CHAR columns may include trailing space padding, so Trim() is required.
                byte[] b => Guid.Parse(System.Text.Encoding.ASCII.GetString(b).Trim()),
                _ => throw new InvalidCastException(
                    $"Cannot convert '{value?.GetType().Name}' to Guid.")
            };
        }
    }
}
