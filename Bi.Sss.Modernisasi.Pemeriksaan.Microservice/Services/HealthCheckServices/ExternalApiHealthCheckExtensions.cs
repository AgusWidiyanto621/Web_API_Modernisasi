using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Microservice.Services.HealthCheckServices
{
    public class ExternalApiHealthCheck : IHealthCheck
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ExternalApiHealthCheck(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync("https://api.example.com/ping", cancellationToken);

                return response.IsSuccessStatusCode
                    ? HealthCheckResult.Healthy("API is reachable.")
                    : HealthCheckResult.Unhealthy("API returned an error.");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("API is down.", ex);
            }
        }
    }
}
