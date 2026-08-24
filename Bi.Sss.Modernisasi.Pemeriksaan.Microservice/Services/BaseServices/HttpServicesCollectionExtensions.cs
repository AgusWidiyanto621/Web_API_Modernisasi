namespace Bi.Sss.Modernisasi.Pemeriksaan.Microservice.Services.BaseServices
{
    public static class HttpServicesCollectionExtensions
    {
        public static IServiceCollection AddAppsHttpServices(this IServiceCollection services)
        {
            services.AddScoped(x => { return new HttpClient(); });
            services.AddHttpClient();

            return services;
        }
    }
}
