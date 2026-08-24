using Bi.Sss.Modernisasi.Library.Helpers.CurrentUsers;
using Bi.Sss.Modernisasi.Library.Model.Settings;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.ActionFilters;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Implements;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.SharedService;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Microservice.Services.ApplicationServices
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
            services.AddScoped<IPemeriksaanKomitmenService, PemeriksaanKomitmenService>();
            services.AddScoped<IKomitmenJatuhTempoTetapiBelumSelesaiKpwdnService, KomitmenJatuhTempoTetapiBelumSelesaiKpwdnService>();
            services.AddScoped<IKomitmenYangSelesaiDitindaklanjutiKpwdnService, KomitmenYangSelesaiDitindaklanjutiKpwdnService>();

            services.AddScoped<IAuditeeService, AuditeeService>();
            services.AddScoped<IBidangService, BidangService>();
            services.AddScoped<IDaftarKomitmenKpwdnService, DaftarKomitmenKpwdnService>();
            services.AddScoped<IDaftarPemeriksaanService, DaftarPemeriksaanService>();
            services.AddScoped<IGrafikService, GrafikService>();
            services.AddScoped<IJenisAuditeeService, JenisAuditeeService>();
            services.AddScoped<IKomitmenJatuhTempoDuaBulanKedepanService, KomitmenJatuhTempoDuaBulanKedepanService>();
            services.AddScoped<IKomitmenJatuhTempoTetapiBelumSelesaiKpwdnService, KomitmenJatuhTempoTetapiBelumSelesaiKpwdnService>();
            services.AddScoped<IKomitmenYangSelesaiDitindaklanjutiKpwdnService, KomitmenYangSelesaiDitindaklanjutiKpwdnService>();
            services.AddScoped<IKomitmenYangSelesaiService, KomitmenYangSelesaiService>();
            services.AddScoped<IObjekPemeriksaanService, ObjekPemeriksaanService>();
            services.AddScoped<IPemeriksaanBelumSelesaiService, PemeriksaanBelumSelesaiService>();
            services.AddScoped<IPemeriksaanSelesaiKpwdnService, PemeriksaanSelesaiKpwdnService>();
            services.AddScoped<IRekapKomitmenTidakTerkaitIkuOnlineService, RekapKomitmenTidakTerkaitIkuOnlineService>();

            services.AddScoped<IMenuPermissionService, MenuPermissionService>();
            // filters            
            services.AddScoped<LogPenggunaFilter>();

            // config
            services.Configure<AuthorizationMappingSettings>(configuration.GetSection("AuthorizationMapping"));
            
            return services;
        }
    }
}


