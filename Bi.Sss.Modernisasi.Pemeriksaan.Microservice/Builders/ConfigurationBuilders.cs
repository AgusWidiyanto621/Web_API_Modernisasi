using Bi.Sss.Modernisasi.Library.Configurations;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Microservice.Builders
{
    public static class ConfigurationBuilders
    {
        public static void Build(IConfiguration configuration)
        {
            // database configuration
            var connectionStrings = configuration.GetSection("ConnectionStrings");
            ConfigurationDictionary.ReadConfig("OracleDbContext", connectionStrings["OracleDbContext"]!);

            // redis configuration
            var redis = configuration.GetSection("Redis");
            ConfigurationDictionary.ReadConfig("RedisIsUseRedis", redis["IsUseRedis"]!);
            ConfigurationDictionary.ReadConfig("RedisConnectionString", redis["ConnectionString"]!);
            ConfigurationDictionary.ReadConfig("RedisInstanceName", redis["InstanceName"]!);

            // application logging configuration
            var applicationLoggingSettings = configuration.GetSection("ApplicationLoggingSettings");
            ConfigurationDictionary.ReadConfig("ApplicationLoggingRetainedFileCountLimit", applicationLoggingSettings["RetainedFileCountLimit"]!);
            ConfigurationDictionary.ReadConfig("ApplicationLoggingRollOnFileSizeLimit", applicationLoggingSettings["RollOnFileSizeLimit"]!);
            ConfigurationDictionary.ReadConfig("ApplicationLoggingFileSizeLimitBytes", applicationLoggingSettings["FileSizeLimitBytes"]!);

            // jwt configuration
            var jwtSettings = configuration.GetSection("JwtSettings");
            ConfigurationDictionary.ReadConfig("JwtSecretKey", jwtSettings["SecretKey"]!);
            ConfigurationDictionary.ReadConfig("JwtIssuer", jwtSettings["Issuer"]!);
            ConfigurationDictionary.ReadConfig("JwtAudience", jwtSettings["Audience"]!);
            ConfigurationDictionary.ReadConfig("JwtAccessTokenExpirationMinutes", jwtSettings["AccessTokenExpirationMinutes"]!);
            ConfigurationDictionary.ReadConfig("JwtRefreshTokenExpirationDays", jwtSettings["RefreshTokenExpirationDays"]!);
        }
    }
}
