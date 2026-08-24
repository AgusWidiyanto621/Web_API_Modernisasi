using Bi.Sss.Modernisasi.EFRepository.Interfaces;
using Bi.Sss.Modernisasi.Library.Configurations;
using Bi.Sss.Modernisasi.Library.Helpers.Jwt;
using Bi.Sss.Modernisasi.Moneter.Infrastructure.Data;
using Bi.Sss.Modernisasi.Moneter.Infrastructure.Data.Dapper;
using Bi.Sss.Modernisasi.Moneter.Infrastructure.Provider;
using Bi.Sss.Modernisasi.Moneter.Infrastructure.Repositories.Implements;
using Bi.Sss.Modernisasi.Moneter.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bi.Sss.Modernisasi.Moneter.Microservice.Services.InfrastructureServices
{
    public static class InfrastructureServicesCollectionExtensions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Only enable sensitive data logging in Development to avoid leaking PII / SQL parameter values to logs in Production.
            var isDevelopment = string.Equals(
                Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
                "Development",
                StringComparison.OrdinalIgnoreCase);

            // context            
            //services.AddDbContext<OracleDbContext>(x => x.UseOracle(ConfigurationDictionary.GetConfig("OracleDbContext"))
            //    .LogTo(Console.WriteLine, LogLevel.Information) 
            //    .EnableSensitiveDataLogging());

            services.AddDbContext<OracleDbContext>((sp, options) =>
            {
                options.UseOracle(ConfigurationDictionary.GetConfig("OracleDbContext"))
                            .LogTo(Console.WriteLine, LogLevel.Information)
                            .EnableSensitiveDataLogging(isDevelopment);
            });

            //services.AddTransient(typeof(IEFContextProvider), typeof(OracleContextProvider));
            services.AddScoped<IEFContextProvider, OracleContextProvider>();

            // dapper context and repositories
            services.AddScoped<IDapperContext>(provider => new DapperContext(ConfigurationDictionary.GetConfig("OracleDbContext")!));
            
            // jwt provider            
            services.AddJwtAuthentication(ConfigurationDictionary.GetConfig("JwtIssuer")!,
                ConfigurationDictionary.GetConfig("JwtAudience")!,
                ConfigurationDictionary.GetConfig("JwtSecretKey")!);

            // repository services
            services.AddScoped<ILogAplikasiRepository, LogAplikasiRepository>();
            services.AddScoped<ILogPenggunaRepository, LogPenggunaRepository>();

            return services;
        }
    }
}
