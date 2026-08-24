using Bi.Sss.Modernisasi.Library.Configurations;

namespace Bi.Sss.Modernisasi.Moneter.Microservice.Builders
{
    public static class ConfigurationBuilders
    {
        public static void Build(IConfiguration configuration)
        {
            // database configuration
            var connectionStrings = configuration.GetSection("ConnectionStrings");
            var oracleConnectionString = ApplyOracleDataSourceOverride(
                connectionStrings["OracleDbContext"]!,
                configuration.GetSection("OracleConnection")["DataSourceOverride"]);
            ConfigurationDictionary.ReadConfig("OracleDbContext", oracleConnectionString);

            var etlConfig = configuration.GetSection("EtlConfig");
            ConfigurationDictionary.ReadConfig("BaseUrlEtlConfig", etlConfig["BaseUrl"]!);
            ConfigurationDictionary.ReadConfig("ApiKeyEtl", etlConfig["ApiKey"]!);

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

            // ldap configuration
            var ldapSettings = configuration.GetSection("LdapSettings");
            ConfigurationDictionary.ReadConfig("LdapServer", ldapSettings["Host"] ?? ldapSettings["Server"]!);
            ConfigurationDictionary.ReadConfig("LdapPort", ldapSettings["Port"]!);
            ConfigurationDictionary.ReadConfig("LdapUseSsl", ldapSettings["UseSsl"]!);
            ConfigurationDictionary.ReadConfig("LdapBaseDn", ldapSettings["BaseDn"]!);
            ConfigurationDictionary.ReadConfig("LdapBindDn", ldapSettings["BindDn"] ?? string.Empty);
            ConfigurationDictionary.ReadConfig("LdapBindPassword", ldapSettings["BindPassword"] ?? string.Empty);

            // email configuration
            var emailSettings = configuration.GetSection("EmailSettings");
            ConfigurationDictionary.ReadConfig("EmailSmtpServer", emailSettings["SmtpServer"]!);
            ConfigurationDictionary.ReadConfig("EmailPort", emailSettings["Port"]!);
            ConfigurationDictionary.ReadConfig("EmailSenderName", emailSettings["SenderName"]!);
            ConfigurationDictionary.ReadConfig("EmailSenderEmail", emailSettings["SenderEmail"]!);
            ConfigurationDictionary.ReadConfig("EmailUsername", emailSettings["Username"]!);
            ConfigurationDictionary.ReadConfig("EmailPassword", emailSettings["Password"]!);
            ConfigurationDictionary.ReadConfig("EmailUseSSL", emailSettings["UseSSL"]!);
        }

        private static string ApplyOracleDataSourceOverride(
            string connectionString,
            string? dataSourceOverride)
        {
            if (string.IsNullOrWhiteSpace(connectionString)
                || string.IsNullOrWhiteSpace(dataSourceOverride))
            {
                return connectionString;
            }

            const string dataSourcePrefix = "Data Source=";
            const string userIdSeparator = ";User Id=";

            var dataSourceStart = connectionString.IndexOf(
                dataSourcePrefix,
                StringComparison.OrdinalIgnoreCase);
            var userIdStart = connectionString.IndexOf(
                userIdSeparator,
                StringComparison.OrdinalIgnoreCase);

            if (dataSourceStart < 0 || userIdStart <= dataSourceStart)
            {
                return connectionString;
            }

            var credentialPart = connectionString[userIdStart..];
            return $"{dataSourcePrefix}{dataSourceOverride.Trim()}{credentialPart}";
        }
    }
}
