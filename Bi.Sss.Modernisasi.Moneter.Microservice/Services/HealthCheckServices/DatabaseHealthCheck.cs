using Bi.Sss.Modernisasi.Moneter.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Bi.Sss.Modernisasi.Moneter.Microservice.Services.HealthCheckServices
{
    public class DatabaseHealthCheck : IHealthCheck
    {
        private readonly OracleDbContext _dbContext;

        public DatabaseHealthCheck(OracleDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                await _dbContext.Database.ExecuteSqlRawAsync("SELECT 1 FROM DUAL", cancellationToken);
                return HealthCheckResult.Healthy("OracleDbContext is reachable");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy($"OracleDbContext failed: {ex.Message}");
            }
        }
    }
}
