
using Azure;
using Bi.Sss.Modernisasi.Library.Configurations;
using System.Buffers.Text;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;


namespace Bi.Sss.Modernisasi.Moneter.Application.SharedService
{
    public class ApiEtlService : IApiEtlService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ApiEtlService(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<TResponse?> PostEtlAsync<TRequest, TResponse>(string url, TRequest request)
        {
            var baseUrl = ConfigurationDictionary.GetConfig("BaseUrlEtlConfig"); // Misal: http://10.28.224.62:8100/
            var apiKey = ConfigurationDictionary.GetConfig("ApiKeyEtl");

            if (string.IsNullOrWhiteSpace(baseUrl)) throw new InvalidOperationException("BaseUrlEtlConfig kosong.");
            if (string.IsNullOrWhiteSpace(apiKey)) throw new InvalidOperationException("ApiKeyEtl kosong.");

            // Gabungkan Full URL secara manual agar TIDAK dipotong oleh HttpClient.BaseAddress
            var fullUrl = new Uri(new Uri(baseUrl.TrimEnd('/') + "/"), url.TrimStart('/'));

            var client = _httpClientFactory.CreateClient("ApiEtl");
            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);
            client.DefaultRequestHeaders.Add("Accept", "application/json");

            // Tambahkan opsi NamingPolicy CamelCase
            var serializeOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            // Serialize dengan opsi camelCase
            var jsonPayload = JsonSerializer.Serialize(request, serializeOptions);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            // Log URL persis yang ditembak
            Console.WriteLine($"=== MENEMBAK KE URL: {fullUrl} ===");

            var response = await client.PostAsync(fullUrl, content);

            // Jika masih 404, log ini akan membantu meyakinkan endpoint mana yang dipanggil
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"[ERROR ETL] Status: {response.StatusCode} | URL: {fullUrl}");
            }

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(json)) return default;

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<TResponse>(json, options);
        }

    }
}
