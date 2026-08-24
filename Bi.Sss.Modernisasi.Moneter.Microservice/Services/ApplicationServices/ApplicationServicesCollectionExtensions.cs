using Bi.Sss.Modernisasi.Library.Helpers.CurrentUsers;
using Bi.Sss.Modernisasi.Library.Model.Settings;
using Bi.Sss.Modernisasi.Moneter.Application.ActionFilters;
using Bi.Sss.Modernisasi.Moneter.Application.Interfaces;
using Bi.Sss.Modernisasi.Moneter.Application.Services.Implements;
using Bi.Sss.Modernisasi.Moneter.Application.Services.Interfaces;
using Bi.Sss.Modernisasi.Moneter.Application.SharedService;

namespace Bi.Sss.Modernisasi.Moneter.Microservice.Services.ApplicationServices
{
    public static class ApplicationServicesCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            // base application services
            services.AddHttpContextAccessor();
            services.AddScoped(typeof(ISharedService<>), typeof(SharedService<>));
            services.AddScoped<ICurrentUserService, CurrentUserService>();

            // application services         
            services.AddScoped<ILogAplikasiService, LogAplikasiService>();
            services.AddScoped<ILogPenggunaService, LogPenggunaService>();
            services.AddScoped<IApiEtlService, ApiEtlService>();
            services.AddScoped<ISummaryULNService, SummaryULNService>();
            services.AddScoped<IProfileULNService, ProfileULNService>();
            // filters            
            services.AddScoped<LogPenggunaFilter>();

            // config
            services.Configure<AuthorizationMappingSettings>(configuration.GetSection("AuthorizationMapping"));
            
            return services;
        }
    }
}


