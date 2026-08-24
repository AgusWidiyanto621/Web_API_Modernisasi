using Bi.Sss.Modernisasi.Library.Configurations;
using Serilog;
using Serilog.Events;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Microservice.Services.LoggerServices
{
    public static class LoggerHostExtensions
    {
        public static IHostBuilder UseCustomLogger(this IHostBuilder host, string logsPath, string assemblyName)
        {
            int retainedFileCountLimit = int.TryParse(ConfigurationDictionary.GetConfig("ApplicationLoggingRetainedFileCountLimit"), out var retainedFileCountLimitValue) ? retainedFileCountLimitValue : 7;
            var raw = ConfigurationDictionary.GetConfig("ApplicationLoggingRollOnFileSizeLimit");
            bool rollOnFileSizeLimit = bool.TryParse(raw, out var rollOnFileSizeLimitValue) ? rollOnFileSizeLimitValue : raw == "true" ? true : raw == "false" ? false : false;
            int fileSizeLimitBytes = int.TryParse(ConfigurationDictionary.GetConfig("ApplicationLoggingFileSizeLimitBytes"), out var fileSizeLimitBytesValue) ? fileSizeLimitBytesValue : 10485760;

            host.UseSerilog((context, services, configuration) =>
            {
                configuration
                    //.ReadFrom.Configuration(context.Configuration)
                    //.ReadFrom.Services(services)
                    .MinimumLevel.Information()
                    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Error)
                    .MinimumLevel.Override("System", LogEventLevel.Warning)
                    .Enrich.FromLogContext();

                // override file sink if argument provided
                if (!string.IsNullOrEmpty(logsPath))
                {
                    // file log name
                    var logsFullname = Path.Combine(logsPath, string.Format("{0}-.txt", assemblyName));

                    var fullPath = Path.GetFullPath(logsFullname);
                    var dir = Path.GetDirectoryName(fullPath);

                    if (!Directory.Exists(dir))
                        Directory.CreateDirectory(dir!);

                    configuration.WriteTo.Logger(lc =>
                    {
                        lc.WriteTo.File(
                            path: fullPath!,
                            rollingInterval: RollingInterval.Day,
                            retainedFileCountLimit: retainedFileCountLimit, // 7,
                            rollOnFileSizeLimit: rollOnFileSizeLimit, // true,
                            fileSizeLimitBytes: fileSizeLimitBytes, // 10485760,
                            restrictedToMinimumLevel: LogEventLevel.Verbose,
                            outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}",
                            shared: true
                        );
                    });

                    //configuration.WriteTo.Console();
                }
                else
                {
                    configuration.WriteTo.Console();
                }
            });

            return host;
        }
    }
}
