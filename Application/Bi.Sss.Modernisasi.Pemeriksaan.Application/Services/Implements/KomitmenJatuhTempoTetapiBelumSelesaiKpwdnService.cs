using Bi.Sss.Modernisasi.Library.Helpers.CurrentUsers;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Request;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Response;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Shared.Constant;
using Bi.Sss.Modernisasi.Library.Model.Messages.Request;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.MapToDtos;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.SharedService;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Data;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Interfaces;
using Microsoft.Extensions.Logging;
using System.Data.Entity;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;


namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Implements
{
    // Tabel legacy KOMITMEN_JATUH_TEMPO_TETAPI_BELUM_SELESAI_KPWDN — IDK tidak auto-increment
    // (tidak ada sequence/trigger di DB), jadi di-generate manual (MAX(IDK)+1) di CreateAsync.
    // Form UI cuma menangkap Jenis/TanggalAwal/TanggalAkhir/Keterangan — field lain yang wajib
    // diisi (IDP, NOK, KATEGORI_DETAIL, KOMITMEN, KATEGORI) diisi default otomatis di sini,
    // bukan dari input user (belum ada kebutuhan UI untuk itu).
    public class KomitmenJatuhTempoTetapiBelumSelesaiKpwdnService : IKomitmenJatuhTempoTetapiBelumSelesaiKpwdnService
    {
        private const string DefaultKategori = "Operasional";

        private readonly IKomitmenJatuhTempoTetapiBelumSelesaiKpwdnRepository _repository;
        private readonly ICurrentUserService _currentUser;

        public KomitmenJatuhTempoTetapiBelumSelesaiKpwdnService(
            IKomitmenJatuhTempoTetapiBelumSelesaiKpwdnRepository repository,
            ICurrentUserService currentUser)
        {
            _repository = repository;
            _currentUser = currentUser;
        }

        public async Task<PagedResponse<KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto>> SearchAsync(PagedRequest req)
        {
            var query = _repository.GetQueryable().AsQueryable();

            if (req.Filters is not null && req.Filters.TryGetValue("Kategori", out var kategoriFilter)
                && kategoriFilter.Value is not null && !string.IsNullOrWhiteSpace(kategoriFilter.Value.ToString()))
        {
                var kategori = kategoriFilter.Value.ToString();
                query = query.Where(x => x.Kategori == kategori);
            }

            query = ApplySort(query, req.SortBy, req.Descending);

            var pageNumber = Math.Max(1, req.PageNumber);
            var pageSize = Math.Max(1, req.PageSize);

            var total = await query.CountAsync();
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var dtoItems = items.Select(ToDto).ToList();

            return new PagedResponse<KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto>(dtoItems, total, pageNumber, pageSize);
            }

        public async Task<KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto?> GetByIdAsync(int idk)
            {
            var entity = await _repository.Retrieve(x => x.Idk == idk);
            return entity is null ? null : ToDto(entity);
            }

        public async Task<KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto> CreateAsync(KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto req)
        {
            var maxIdk = await _repository.GetQueryable().MaxAsync(x => (int?)x.Idk) ?? 0;
            var newIdk = maxIdk + 1;

            var entity = new KomitmenJatuhTempoTetapiBelumSelesaiKpwdnEntity
            {
                Idk = newIdk,
                Idp = newIdk,
                Nok = 1,
                KategoriDetail = req.Jenis,
                Komitmen = req.Keterangan,
                Kategori = DefaultKategori,
                TargetSelesai = req.TanggalAkhir,
                TanggalSelesai = null,
                TanggalAwal = req.TanggalAwal,
                TanggalAkhir = req.TanggalAkhir,
                Jenis = req.Jenis,
                Keterangan = req.Keterangan,
                StatusData = 1,
                StatusApproval = 0,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = _currentUser.Username,
            };

            await _repository.Create(entity);

            return ToDto(entity);
            }

        public async Task<KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto?> UpdateAsync(KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto req)
            {
            var dbContext = (OracleDbContext)await _repository.GetDbContext();
            var entity = await dbContext.KomitmenJatuhTempoTetapiBelumSelesaiKpwdns.FirstOrDefaultAsync(x => x.Idk == req.Idk);
            if (entity is null) return null;

            entity.Jenis = req.Jenis;
            entity.TanggalAwal = req.TanggalAwal;
            entity.TanggalAkhir = req.TanggalAkhir;
            entity.Keterangan = req.Keterangan;
            entity.ModifiedDate = DateTime.UtcNow;
            entity.ModifiedBy = _currentUser.Username;

            await dbContext.SaveChangesAsync();

            return ToDto(entity);
            }

        public async Task<bool> DeleteAsync(int idk)
        {
            var entity = await _repository.Retrieve(x => x.Idk == idk);
            if (entity is null) return false;

            await _repository.Delete(entity);
            return true;
        }

        // Dipakai LaporanController — beda dari SearchAsync(PagedRequest) di atas (dipakai
        // controller CRUD dedicated-nya), lihat komentar di interface.
        public async Task<ResponseServiceModel<PagedResponse<KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto>>> SearchAsync(KomitmenJatuhTempoTetapiBelumSelesaiKpwdnRequestDto req)
        {
            var response = new PagedResponse<KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto>(
                items: new List<KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto>(),
                totalRecords: 0,
                pageNumber: 0,
                pageSize: 0
            );

            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                Expression<Func<KomitmenJatuhTempoTetapiBelumSelesaiKpwdnEntity, bool>> filter = x =>
                    (string.IsNullOrEmpty(req.JenisAuditee) || (!string.IsNullOrEmpty(x.Jenis) && x.Jenis.Contains(req.JenisAuditee))) &&
                    (string.IsNullOrEmpty(req.Kategori) || x.Kategori == req.Kategori);

                var pagedData = await _repository.GetQueryable()
                    .GetPagedAsync(
                        filter: filter,
                        pageNumber: req?.PageNumber ?? 1,
                        pageSize: req?.PageSize ?? 10,
                        orderBy: q => q.OrderByDescending(x => x.CreatedDate)
                    );

                response = new PagedResponse<KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto>(
                    items: pagedData.Items.Select(ToDto).ToList(),
                    totalRecords: pagedData.TotalRecords,
                    pageNumber: pagedData.PageNumber,
                    pageSize: pagedData.PageSize
                );
            }
            catch (Exception)
            {
                kodeError = KodeErrorConstant.ERR500;
            }

            return ResponseServiceFactory.SetResponseService(kodeError, response);
        }

        public async Task<ResponseServiceModel<List<KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto>>> DownloadAsync(KomitmenJatuhTempoTetapiBelumSelesaiKpwdnRequestDto req)
        {
            var response = new List<KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto>();
            string kodeError = KodeErrorConstant.SUCCESS;

            try
            {
                Expression<Func<KomitmenJatuhTempoTetapiBelumSelesaiKpwdnEntity, bool>> filter = x =>
                    (string.IsNullOrEmpty(req.JenisAuditee) || (!string.IsNullOrEmpty(x.Jenis) && x.Jenis.Contains(req.JenisAuditee))) &&
                    (string.IsNullOrEmpty(req.Kategori) || x.Kategori == req.Kategori);

                var data = await _repository.GetQueryable()
                    .Where(filter)
                    .OrderByDescending(x => x.CreatedDate)
                    .ToListAsync();

                response = data.Select(ToDto).ToList();
            }
            catch (Exception)
            {
                kodeError = KodeErrorConstant.ERR500;
            }

            return ResponseServiceFactory.SetResponseService(kodeError, response);
        }

        private static IQueryable<KomitmenJatuhTempoTetapiBelumSelesaiKpwdnEntity> ApplySort(
            IQueryable<KomitmenJatuhTempoTetapiBelumSelesaiKpwdnEntity> query, string? sortBy, bool descending)
        {
            return (sortBy ?? "").ToLowerInvariant() switch
            {
                "tanggalawal" => descending ? query.OrderByDescending(x => x.TanggalAwal) : query.OrderBy(x => x.TanggalAwal),
                "tanggalakhir" => descending ? query.OrderByDescending(x => x.TanggalAkhir) : query.OrderBy(x => x.TanggalAkhir),
                "keterangan" => descending ? query.OrderByDescending(x => x.Keterangan) : query.OrderBy(x => x.Keterangan),
                _ => descending ? query.OrderByDescending(x => x.Jenis) : query.OrderBy(x => x.Jenis),
            };
        }

        private static KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto ToDto(KomitmenJatuhTempoTetapiBelumSelesaiKpwdnEntity e) => new()
        {
            Idk = e.Idk,
            Idp = e.Idp,
            Nok = e.Nok,
            PosisiPem = e.PosisiPem,
            KategoriDetail = e.KategoriDetail,
            Komitmen = e.Komitmen,
            TargetSelesai = e.TargetSelesai,
            TanggalSelesai = e.TanggalSelesai,
            TanggalAwal = e.TanggalAwal,
            TanggalAkhir = e.TanggalAkhir,
            Jenis = e.Jenis,
            Kategori = e.Kategori,
            Keterangan = e.Keterangan,
            StatusData = e.StatusData,
            StatusApproval = e.StatusApproval,
            CreatedDate = e.CreatedDate,
            CreatedBy = e.CreatedBy,
            ModifiedDate = e.ModifiedDate,
            ModifiedBy = e.ModifiedBy,
            ApprovedDate = e.ApprovedDate,
            ApprovedBy = e.ApprovedBy,
        };
    }
}
