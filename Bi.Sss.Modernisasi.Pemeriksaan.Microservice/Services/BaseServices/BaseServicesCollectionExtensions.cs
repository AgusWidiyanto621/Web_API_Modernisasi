using Bi.Sss.Modernisasi.EFRepository.Implements.Repository;
using Bi.Sss.Modernisasi.EFRepository.Implements.UnitOfWork;
using Bi.Sss.Modernisasi.EFRepository.Interfaces;
using Bi.Sss.Modernisasi.EFRepository.Services.BaseRepository;
using Bi.Sss.Modernisasi.EFRepository.Services.BaseService;
using Bi.Sss.Modernisasi.Library.Helpers.Urls;
using Bi.Sss.Modernisasi.Library.Mappers;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Microservice.Services.BaseServices
{
    public static class BaseServicesCollectionExtensions
    {
        public static IServiceCollection AddBaseServices(this IServiceCollection services)
        {
            // base service
            services.AddScoped(typeof(IEFRepository<>), typeof(EFRepository<>));
            services.AddScoped(typeof(IEFUnitOfWork), typeof(EFUnitOfWork));

            services.AddScoped(typeof(IBaseEFRepository<>), typeof(BaseEFRepository<>));
            services.AddScoped(typeof(IBaseEFService<>), typeof(BaseEFService<>));

            // helpers
            services.AddScoped<IUrlHelper, UrlHelper>();

            // mappers
            services.AddScoped<ISimpleMapper, SimpleMapper>();

            return services;
        }
    }
}
