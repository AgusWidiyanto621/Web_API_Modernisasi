namespace Bi.Sss.Modernisasi.Pemeriksaan.Microservice.Services.LoggerServices
{
    public static class LoggerServicesCollectionExtensions
    {
        public static IServiceCollection AddLoggerServices(this IServiceCollection services, IConfiguration configuration)
        {
            //// Configure Serilog from appsettings.json
            //Log.Logger = new LoggerConfiguration()
            //    .ReadFrom.Configuration(configuration)
            //    .MinimumLevel.Information()
            //    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            //    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Error)
            //    .Enrich.FromLogContext()
            //    //.WriteTo.Console()
            //    // Add custom enrichment here if needed
            //    .CreateLogger();

            //// Register Serilog as the logging provider
            //services.AddLogging(loggingBuilder =>
            //{
            //    loggingBuilder.ClearProviders();
            //    loggingBuilder.AddSerilog(dispose: true);
            //    //loggingBuilder.AddConsole();
            //});

            return services;
        }
    }
}
