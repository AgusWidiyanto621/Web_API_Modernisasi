using Bi.Sss.Modernisasi.Library.Configurations;
using Bi.Sss.Modernisasi.Moneter.Application.SharedService;
using Microsoft.AspNetCore.Authentication.OAuth;
using System.Net;

namespace Bi.Sss.Modernisasi.Moneter.Microservice.Services.BaseServices
{
    public static class HttpServicesCollectionExtensions
    {
        public static IServiceCollection AddAppsHttpServices(this IServiceCollection services)
        {
            string baseUrl = ConfigurationDictionary.GetConfig("BaseUrlEtlConfig")!;
            services.AddScoped(x => { return new HttpClient(); });
            services.AddHttpClient("ApiEtl");
            services.AddScoped<IApiEtlService, ApiEtlService>();

            return services;
        }

       
    }
}
