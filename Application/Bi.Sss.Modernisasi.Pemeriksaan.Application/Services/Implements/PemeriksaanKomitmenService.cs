using Bi.Sss.Modernisasi.Library.Helpers.CurrentUsers;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Request.PemeriksaanKomitmen;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Response.PemeriksaanKomitmen;
using Bi.Sss.Modernisasi.Library.Model.Messages.Request;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.MapToDtos;
using Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Interfaces;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Data;
using Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Services.Implements
{
    public class PemeriksaanKomitmenService : IPemeriksaanKomitmenService
    {
        private readonly ILogger<PemeriksaanKomitmenService> _logger;
        private readonly IPemeriksaanKomitmenRepository _repository;
        private readonly ICurrentUserService _currentUser;
        private readonly IHostEnvironment _environment;

        public PemeriksaanKomitmenService(
            ILogger<PemeriksaanKomitmenService> logger,
            IPemeriksaanKomitmenRepository repository,
            ICurrentUserService currentUser,
            IHostEnvironment environment)
        {
            _logger = logger;
            _repository = repository;
            _currentUser = currentUser;
            _environment = environment;
        }

        public async Task<PagedResponse<PemeriksaanKomitmenDto>> SearchAsync(PagedRequest req)
        {
            var query = _repository.GetQueryable()
                .Include(x => x.TimPemeriksa)
                .Include(x => x.KomitmenItems)
                .AsQueryable();

            // Satu-satunya filter yang dipakai UI saat ini (lihat BuildRequest di
            // InputPemeriksaanDanKomitmen.razor) — diterapkan manual, sama seperti
            // PemeriksaanKomitmenDummyDataStore.Query, bukan lewat filter generik.
            if (req.Filters is not null
                && req.Filters.TryGetValue(nameof(PemeriksaanKomitmenDto.AuditeeId), out var auditeeFilter)
                && Guid.TryParse(auditeeFilter.Value?.ToString(), out var auditeeId))
            {
                query = query.Where(x => x.AuditeeId == auditeeId);
            }

            var pageNumber = Math.Max(1, req.PageNumber);
            var pageSize = Math.Max(1, req.PageSize);

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(x => x.CreatedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var dtoItems = items.Select(EntityDtoMapper.ToPemeriksaanKomitmenDto).ToList();

            return new PagedResponse<PemeriksaanKomitmenDto>(dtoItems, total, pageNumber, pageSize);
        }

        public async Task<PemeriksaanKomitmenDto?> GetByIdAsync(Guid id)
        {
            var entity = await _repository.GetQueryable()
                .Include(x => x.TimPemeriksa)
                .Include(x => x.KomitmenItems)
                .FirstOrDefaultAsync(x => x.Id == id);

            return entity is null ? null : EntityDtoMapper.ToPemeriksaanKomitmenDto(entity);
        }

        public async Task<PemeriksaanKomitmenDto> CreateAsync(PemeriksaanKomitmenRequestDto req)
        {
            var maxNomor = await _repository.GetQueryable().MaxAsync(x => (int?)x.NomorPemeriksaan) ?? 0;

            var entity = new PemeriksaanKomitmenEntity
            {
                Id = Guid.NewGuid(),
                NomorPemeriksaan = maxNomor + 1,
                CreatedBy = _currentUser.Username,
                CreatedDate = DateTime.UtcNow,
            };
            EntityDtoMapper.ApplyPemeriksaanKomitmenRequest(entity, req);
            entity.TimPemeriksa = EntityDtoMapper.ToTimPemeriksaEntities(req.TimPemeriksa, entity.Id);
            entity.KomitmenItems = EntityDtoMapper.ToKomitmenItemEntities(req.KomitmenItems, entity.Id);

            await _repository.Create(entity);

            return EntityDtoMapper.ToPemeriksaanKomitmenDto(entity);
        }

        public async Task<PemeriksaanKomitmenDto?> UpdateAsync(PemeriksaanKomitmenRequestDto req)
        {
            var dbContext = (OracleDbContext)await _repository.GetDbContext();

            var entity = await dbContext.PemeriksaanKomitmen
                .Include(x => x.TimPemeriksa)
                .Include(x => x.KomitmenItems)
                .FirstOrDefaultAsync(x => x.Id == req.Id);

            if (entity is null) return null;

            EntityDtoMapper.ApplyPemeriksaanKomitmenRequest(entity, req);
            entity.ModifiedBy = _currentUser.Username;
            entity.ModifiedDate = DateTime.UtcNow;

            // Tim Pemeriksa: request tidak membawa identitas per-baris → full replace,
            // sama seperti PemeriksaanKomitmenDummyDataStore.ResolveTimPemeriksa.
            dbContext.PemeriksaanTim.RemoveRange(entity.TimPemeriksa);
            entity.TimPemeriksa.Clear();
            foreach (var row in EntityDtoMapper.ToTimPemeriksaEntities(req.TimPemeriksa, entity.Id))
                entity.TimPemeriksa.Add(row);

            // Komitmen: diff by Id (bukan full-replace) — Id dipakai menu terpisah
            // "Update Komitmen" di luar form ini, jadi harus dipertahankan untuk baris
            // yang tidak berubah. Sama seperti ResolveKomitmenList (Id ?? NewGuid()).
            var incoming = (req.KomitmenItems ?? [])
                .Where(x => !string.IsNullOrWhiteSpace(x.NamaKomitmen))
                .ToList();
            var incomingIds = incoming.Where(x => x.Id.HasValue).Select(x => x.Id!.Value).ToHashSet();

            var toRemove = entity.KomitmenItems.Where(x => !incomingIds.Contains(x.Id)).ToList();
            foreach (var row in toRemove)
            {
                entity.KomitmenItems.Remove(row);
                dbContext.PemeriksaanKomitmenItem.Remove(row);
            }

            foreach (var reqItem in incoming)
            {
                var existing = reqItem.Id.HasValue
                    ? entity.KomitmenItems.FirstOrDefault(x => x.Id == reqItem.Id.Value)
                    : null;

                if (existing is not null)
                {
                    EntityDtoMapper.ApplyKomitmenItemRequest(existing, reqItem);
                }
                else
                {
                    entity.KomitmenItems.Add(new KomitmenItemEntity
                    {
                        Id = reqItem.Id ?? Guid.NewGuid(),
                        PemeriksaanKomitmenId = entity.Id,
                        NamaKomitmen = reqItem.NamaKomitmen,
                        TargetSelesai = reqItem.TargetSelesai,
                        Status = string.IsNullOrWhiteSpace(reqItem.Status) ? "Belum Selesai" : reqItem.Status,
                        TanggalSelesai = reqItem.TanggalSelesai,
                        Keterangan = reqItem.Keterangan,
                    });
                }
            }

            await dbContext.SaveChangesAsync();

            return EntityDtoMapper.ToPemeriksaanKomitmenDto(entity);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _repository.Retrieve(x => x.Id == id);
            if (entity is null) return false;

            await _repository.Delete(entity);
            return true;
        }

        // Disimpan di disk lokal microservice (bukan BLOB DB) — mengikuti pola yang sudah
        // dipakai fitur Tikmi KKS/Kertas Kerja (lihat AssessmentService.Upload.cs di repo
        // Tikmi-Microservice): folder Uploads/{fitur}/{yyyy-MM-dd}/{timestamp}_{namafile},
        // path fisiknya disimpan di DOKUMEN_PATH, DOKUMEN_NAMA tetap nama tampilan.
        public async Task<bool> UploadDokumenAsync(Guid id, IFormFile file)
        {
            var dbContext = (OracleDbContext)await _repository.GetDbContext();
            var entity = await dbContext.PemeriksaanKomitmen.FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null) return false;

            var dir = Path.Combine(_environment.ContentRootPath, "Uploads", "pemeriksaan-komitmen", DateTime.Now.ToString("yyyy-MM-dd"));
            Directory.CreateDirectory(dir);

            var safeFileName = Path.GetFileName(file.FileName);
            var path = Path.Combine(dir, $"{DateTime.Now:yyyyMMddHHmmssfff}_{safeFileName}");

            await using (var stream = File.Create(path))
            {
                await file.CopyToAsync(stream);
            }

            var previousPath = entity.DokumenPath;

            entity.DokumenNama = safeFileName;
            entity.DokumenPath = path;
            entity.ModifiedBy = _currentUser.Username;
            entity.ModifiedDate = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            // Hapus file lama setelah DB commit berhasil, supaya tidak menumpuk saat dokumen diganti.
            if (!string.IsNullOrWhiteSpace(previousPath) && File.Exists(previousPath))
            {
                try { File.Delete(previousPath); }
                catch (Exception ex) { _logger.LogWarning(ex, "Gagal hapus dokumen lama {Path}", previousPath); }
            }

            return true;
        }

        public async Task<(byte[] Bytes, string FileName, string ContentType)?> DownloadDokumenAsync(Guid id)
        {
            var entity = await _repository.GetQueryable().FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null || string.IsNullOrWhiteSpace(entity.DokumenPath) || !File.Exists(entity.DokumenPath))
                return null;

            var bytes = await File.ReadAllBytesAsync(entity.DokumenPath);
            var fileName = string.IsNullOrWhiteSpace(entity.DokumenNama) ? Path.GetFileName(entity.DokumenPath) : entity.DokumenNama!;
            return (bytes, fileName, GetContentType(fileName));
        }

        private static string GetContentType(string fileName)
        {
            var ext = Path.GetExtension(fileName).ToLowerInvariant();
            return ext switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                _ => "application/octet-stream",
            };
        }
    }
}
