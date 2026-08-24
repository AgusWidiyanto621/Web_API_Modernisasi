using Bi.Sss.Modernisasi.Library.Caches.RedisCache;
using Bi.Sss.Modernisasi.Library.Configurations;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Helpers;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Microservice.Services.ApplicationServices
{
    public static class CacheServicesCollectionExtensions
    {
        public static IServiceCollection AddCacheServices(this IServiceCollection services, IConfiguration configuration)
        {
            // IMemoryCache
            services.AddMemoryCache();

            // Redis configuration
            var redisConnectionString = ConfigurationDictionary.GetConfig("RedisConnectionString");
            var redisInstanceName = ConfigurationDictionary.GetConfig("RedisInstanceName") ?? string.Empty;

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = !string.IsNullOrWhiteSpace(redisConnectionString)
                    ? redisConnectionString
                    : "localhost:6379"; // fallback default — KodeErrorService handles miss gracefully
                options.InstanceName = redisInstanceName;
            });

            services.AddScoped<ICacheService, RedisCacheService>();

            // KodeError service (reads from Redis cache populated by Administration microservice)
            services.AddScoped<IKodeErrorService, KodeErrorService>();

            // Response factory executor
            services.AddScoped<IResponseFactoryExecutor, ResponseFactoryExecutor>();

            return services;
        }
    }
}
