using Bi.Sss.Modernisasi.Library.Mappers;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.AdministrasiPemeriksaan.Response.Auditee;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.AdministrasiPemeriksaan.Response.Bidang;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Laporan.Response;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.RekapEksekutif.Response;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Request.PemeriksaanKomitmen;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Response.ObjekPemeriksaan;
using Bi.Sss.Modernisasi.Library.Model.Dtos.Pemeriksaan.Response.PemeriksaanKomitmen;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.MapToDtos
{
    public static class EntityDtoMapper
    {
        private static readonly ISimpleMapper _mapper = new SimpleMapper();

        public static TTarget Map<TSource, TTarget>(TSource source) where TTarget : new()
        {
            return _mapper.Map<TSource, TTarget>(source);
        }

        public static List<TTarget> MapList<TSource, TTarget>(IEnumerable<TSource> source) where TTarget : new()
        {
            return _mapper.MapList<TSource, TTarget>(source);
        }

        /// <summary>
        /// Mengubah AuditeeEntity ke AuditeeDto.
        /// </summary>
        public static AuditeeDto ToDto(this AuditeeEntity? entity)
        {
            if (entity is null) return null!;

            return new AuditeeDto
            {
                // Core Properties
                Id = entity.Id,
                NamaAuditee = entity.NamaAuditee,
                SingkatanAuditee = entity.SingkatanAuditee,
                StatusAktif = entity.StatusAktif,
                KodeAuditee = entity.KodeAuditee,
                IdJenisAuditee = entity.IdJenisAuditee,
                Kombinasi1 = entity.Kombinasi1,
                Kombinasi2 = entity.Kombinasi2,

                // BaseEntity Properties
                StatusData = entity.StatusData,
                StatusApproval = entity.StatusApproval,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                ModifiedDate = entity.ModifiedDate,
                ModifiedBy = entity.ModifiedBy,
                ApprovedDate = entity.ApprovedDate,
                ApprovedBy = entity.ApprovedBy
            };
        }

        /// <summary>
        /// Mengubah AuditeeDto ke AuditeeEntity (Cocok untuk Insert / Create).
        /// </summary>
        public static AuditeeEntity ToEntity(this AuditeeDto? dto)
        {
            if (dto is null) return null!;

            return new AuditeeEntity
            {
                // Core Properties
                Id = dto.Id,
                NamaAuditee = dto.NamaAuditee,
                SingkatanAuditee = dto.SingkatanAuditee,
                StatusAktif = dto.StatusAktif,
                KodeAuditee = dto.KodeAuditee,
                IdJenisAuditee = dto.IdJenisAuditee,
                Kombinasi1 = dto.Kombinasi1,
                Kombinasi2 = dto.Kombinasi2,

                // BaseEntity Properties
                StatusData = dto.StatusData,
                StatusApproval = dto.StatusApproval,
                CreatedDate = dto.CreatedDate ?? DateTime.UtcNow,
                CreatedBy = dto.CreatedBy,
                ModifiedDate = dto.ModifiedDate,
                ModifiedBy = dto.ModifiedBy,
                ApprovedDate = dto.ApprovedDate,
                ApprovedBy = dto.ApprovedBy
            };
        }

        /// <summary>
        /// Mengubah List AuditeeEntity ke List AuditeeDto dengan aman & efisien.
        /// </summary>
        public static List<AuditeeDto> ToDtoList(this IEnumerable<AuditeeEntity>? entities)
        {
            if (entities is null) return [];
            return entities.Select(e => e.ToDto()).ToList();
        }

        /// <summary>
        /// Mengubah BidangEntity ke BidangDto.
        /// </summary>
        public static BidangDto ToDto(this BidangEntity? entity)
        {
            if (entity is null) return null!;

            return new BidangDto
            {
                // Core Properties
                Id = entity.Id,
                KodeBidang = entity.KodeBidang,
                NamaBidang = entity.NamaBidang,
                StatusAktif = entity.StatusAktif,

                // BaseEntity Properties
                StatusData = entity.StatusData,
                StatusApproval = entity.StatusApproval,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                ModifiedDate = entity.ModifiedDate,
                ModifiedBy = entity.ModifiedBy,
                ApprovedDate = entity.ApprovedDate,
                ApprovedBy = entity.ApprovedBy
            };
        }

        /// <summary>
        /// Mengubah BidangDto ke BidangEntity (Cocok untuk Insert / Create).
        /// </summary>
        public static BidangEntity ToEntity(this BidangDto? dto)
        {
            if (dto is null) return null!;

            return new BidangEntity
            {
                // Core Properties
                Id = dto.Id,
                KodeBidang = dto.KodeBidang,
                NamaBidang = dto.NamaBidang,
                StatusAktif = dto.StatusAktif,

                // BaseEntity Properties
                StatusData = dto.StatusData,
                StatusApproval = dto.StatusApproval,
                CreatedDate = dto.CreatedDate ?? DateTime.UtcNow,
                CreatedBy = dto.CreatedBy,
                ModifiedDate = dto.ModifiedDate,
                ModifiedBy = dto.ModifiedBy,
                ApprovedDate = dto.ApprovedDate,
                ApprovedBy = dto.ApprovedBy
            };
        }

        /// <summary>
        /// Mengubah List BidangEntity ke List BidangDto dengan aman & efisien.
        /// </summary>
        public static List<BidangDto> ToDtoList(this IEnumerable<BidangEntity>? entities)
        {
            if (entities is null) return [];
            return entities.Select(e => e.ToDto()).ToList();
        }

        /// <summary>
        /// Mengubah GrafikEntity ke GrafikDto secara murni.
        /// </summary>
        public static GrafikDto ToDto(GrafikEntity entity)
        {
            if (entity is null) return null!;

            return new GrafikDto
            {
                IdIku = entity.IdIku,
                NamaIku = entity.NamaIku,
                IdDivisi = entity.IdDivisi,
                NamaDivisi = entity.NamaDivisi,
                Bulan = entity.Bulan,
                BelumSelesai = entity.BelumSelesai,
                Selesai = entity.Selesai,

                // BaseEntity Audit Properties
                StatusData = entity.StatusData,
                StatusApproval = entity.StatusApproval,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                ModifiedDate = entity.ModifiedDate,
                ModifiedBy = entity.ModifiedBy,
                ApprovedDate = entity.ApprovedDate,
                ApprovedBy = entity.ApprovedBy
            };
        }

        /// <summary>
        /// Mengubah GrafikDto ke GrafikEntity (Insert / Create).
        /// </summary>
        public static GrafikEntity ToEntity(GrafikDto dto)
        {
            if (dto is null) return null!;

            return new GrafikEntity
            {
                IdIku = dto.IdIku,
                NamaIku = dto.NamaIku,
                IdDivisi = dto.IdDivisi,
                NamaDivisi = dto.NamaDivisi,
                Bulan = dto.Bulan,
                BelumSelesai = dto.BelumSelesai,
                Selesai = dto.Selesai,

                // BaseEntity Properties
                StatusData = dto.StatusData,
                StatusApproval = dto.StatusApproval,
                CreatedDate = dto.CreatedDate ?? DateTime.UtcNow,
                CreatedBy = dto.CreatedBy,
                ModifiedDate = dto.ModifiedDate,
                ModifiedBy = dto.ModifiedBy,
                ApprovedDate = dto.ApprovedDate,
                ApprovedBy = dto.ApprovedBy
            };
        }

        /// <summary>
        /// Helper untuk update data pada Entity yang di-track oleh EF Core.
        /// </summary>
        public static void UpdateFromDto(
            this GrafikEntity entity,
            GrafikDto dto,
            string modifiedBy)
        {
            if (entity is null || dto is null) return;

            entity.NamaIku = dto.NamaIku;
            entity.IdDivisi = dto.IdDivisi;
            entity.NamaDivisi = dto.NamaDivisi;
            entity.Bulan = dto.Bulan;
            entity.BelumSelesai = dto.BelumSelesai;
            entity.Selesai = dto.Selesai;

            // Jejak Audit
            entity.StatusData = dto.StatusData;
            entity.StatusApproval = dto.StatusApproval;
            entity.ModifiedBy = modifiedBy;
            entity.ModifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Mengubah List Entity ke List DTO secara kolektif.
        /// </summary>
        public static List<GrafikDto> ToDtoList(IEnumerable<GrafikEntity>? entities)
        {
            if (entities is null) return new List<GrafikDto>();
            return entities.Select(ToDto).ToList();
        }

        /// <summary>
        /// Mengubah Entity ke DTO secara murni (Type-safe, bebas overhead Reflection/AutoMapper).
        /// </summary>
        public static ObjekPemeriksaanDto ToDto(ObjekPemeriksaanEntity entity)
        {
            if (entity is null) return null!;

            return new ObjekPemeriksaanDto
            {
                Id = entity.Id,
                IdBidang = entity.IdBidang,
                NamaObjekPemeriksaan = entity.NamaObjekPemeriksaan,
                StatusAktif = entity.StatusAktif,

                // Aman dari NullReferenceException jika relasi kosong
                NamaBidang = entity.IdBidangNavigation?.NamaBidang,

                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                ModifiedDate = entity.ModifiedDate,
                ModifiedBy = entity.ModifiedBy
            };
        }

        /// <summary>
        /// Mengubah DTO ke Entity (Sangat cocok untuk skenario Insert/Create baru).
        /// </summary>
        public static ObjekPemeriksaanEntity ToEntity(this ObjekPemeriksaanDto? dto)
        {
            if (dto is null) return null!;

            return new ObjekPemeriksaanEntity
            {
                Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
                IdBidang = dto.IdBidang,
                NamaObjekPemeriksaan = dto.NamaObjekPemeriksaan,
                StatusAktif = dto.StatusAktif,

                // BaseEntity Properties
                StatusData = dto.StatusData,
                StatusApproval = dto.StatusApproval,
                CreatedDate = dto.CreatedDate ?? DateTime.UtcNow,
                CreatedBy = dto.CreatedBy,
                ModifiedDate = dto.ModifiedDate,
                ModifiedBy = dto.ModifiedBy,
                ApprovedDate = dto.ApprovedDate,
                ApprovedBy = dto.ApprovedBy
            };
        }

        /// <summary>
        /// Helper untuk update data pada Entity yang di-track oleh EF Core.
        /// Memastikan ID, CreatedBy & CreatedDate asli tidak tertimpa/hilang.
        /// </summary>
        public static void UpdateFromDto(
            this ObjekPemeriksaanEntity entity,
            ObjekPemeriksaanDto dto,
            string modifiedBy)
        {
            if (entity is null || dto is null) return;

            entity.IdBidang = dto.IdBidang;
            entity.NamaObjekPemeriksaan = dto.NamaObjekPemeriksaan;
            entity.StatusAktif = dto.StatusAktif;

            // Jejak Audit
            entity.StatusData = dto.StatusData;
            entity.StatusApproval = dto.StatusApproval;
            entity.ModifiedBy = modifiedBy;
            entity.ModifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Mengubah List Entity ke List DTO dengan aman & efisien.
        /// </summary>
        public static List<ObjekPemeriksaanDto> ToDtoList(IEnumerable<ObjekPemeriksaanEntity> entities)
        {
            if (entities == null) return new List<ObjekPemeriksaanDto>();

            return entities.Select(x => ToDto(x)).ToList();
        }

        /// <summary>
        /// Mengubah Entity ke DTO secara murni (Type-safe, bebas overhead Reflection/AutoMapper).
        /// </summary>
        public static DaftarKomitmenKpwdnDto ToDto(this DaftarKomitmenKpwdnEntity? entity)
        {
            if (entity is null) return null!;

            return new DaftarKomitmenKpwdnDto
            {
                // Core Properties (dari DaftarKomitmenKpwdnEntity)
                Idk = entity.Idk,
                Idp = entity.Idp,
                Nok = entity.Nok,
                PosisiPem = entity.PosisiPem,
                KategoriDetail = entity.KategoriDetail,
                Komitmen = entity.Komitmen,
                TargetSelesai = entity.TargetSelesai,
                TanggalSelesai = entity.TanggalSelesai,
                TanggalAwal = entity.TanggalAwal,
                TanggalAkhir = entity.TanggalAkhir,
                Jenis = entity.Jenis,
                Kategori = entity.Kategori,
                Keterangan = entity.Keterangan,

                // BaseEntity Properties (Audit & Status)
                StatusData = entity.StatusData,
                StatusApproval = entity.StatusApproval,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                ModifiedDate = entity.ModifiedDate,
                ModifiedBy = entity.ModifiedBy,
                ApprovedDate = entity.ApprovedDate,
                ApprovedBy = entity.ApprovedBy
            };
        }

        /// <summary>
        /// Mengubah DTO ke Entity (Cocok untuk Insert / Create).
        /// </summary>
        public static DaftarKomitmenKpwdnEntity ToEntity(this DaftarKomitmenKpwdnDto? dto)
        {
            if (dto is null) return null!;

            return new DaftarKomitmenKpwdnEntity
            {
                Idk = dto.Idk,
                Idp = dto.Idp,
                Nok = dto.Nok,
                PosisiPem = dto.PosisiPem,
                KategoriDetail = dto.KategoriDetail,
                Komitmen = dto.Komitmen,
                TargetSelesai = dto.TargetSelesai,
                TanggalSelesai = dto.TanggalSelesai,
                TanggalAwal = dto.TanggalAwal,
                TanggalAkhir = dto.TanggalAkhir,
                Jenis = dto.Jenis,
                Kategori = dto.Kategori,
                Keterangan = dto.Keterangan,

                // BaseEntity Properties
                StatusData = dto.StatusData,
                StatusApproval = dto.StatusApproval,
                CreatedDate = dto.CreatedDate ?? DateTime.UtcNow,
                CreatedBy = dto.CreatedBy,
                ModifiedDate = dto.ModifiedDate,
                ModifiedBy = dto.ModifiedBy,
                ApprovedDate = dto.ApprovedDate,
                ApprovedBy = dto.ApprovedBy
            };
        }

        /// <summary>
        /// Mengubah List Entity ke List DTO dengan aman & efisien.
        /// </summary>
        public static List<DaftarKomitmenKpwdnDto> ToDtoList(this IEnumerable<DaftarKomitmenKpwdnEntity>? entities)
        {
            if (entities is null) return [];
            return entities.Select(e => e.ToDto()).ToList();
        }

        /// <summary>
        /// Mengubah Entity ke DTO secara murni (Type-safe, bebas overhead AutoMapper/Reflection).
        /// </summary>
        public static DaftarPemeriksaanDto ToDto(this DaftarPemeriksaanEntity? entity)
        {
            if (entity is null) return null!;

            return new DaftarPemeriksaanDto
            {
                // Core Properties
                Idk = entity.Idk,
                Idp = entity.Idp,
                Nok = entity.Nok,
                PosisiPem = entity.PosisiPem,
                KategoriDetail = entity.KategoriDetail,
                Komitmen = entity.Komitmen,
                TargetSelesai = entity.TargetSelesai,
                TanggalSelesai = entity.TanggalSelesai,
                TanggalAwal = entity.TanggalAwal,
                TanggalAkhir = entity.TanggalAkhir,
                Jenis = entity.Jenis,
                Kategori = entity.Kategori,
                Keterangan = entity.Keterangan,

                // BaseEntity Properties (Audit & Status)
                StatusData = entity.StatusData,
                StatusApproval = entity.StatusApproval,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                ModifiedDate = entity.ModifiedDate,
                ModifiedBy = entity.ModifiedBy,
                ApprovedDate = entity.ApprovedDate,
                ApprovedBy = entity.ApprovedBy
            };
        }

        /// <summary>
        /// Mengubah DTO ke Entity (Sangat cocok untuk skenario Create/Insert baru).
        /// </summary>
        public static DaftarPemeriksaanEntity ToEntity(this DaftarPemeriksaanDto? dto)
        {
            if (dto is null) return null!;

            return new DaftarPemeriksaanEntity
            {
                Idk = dto.Idk,
                Idp = dto.Idp,
                Nok = dto.Nok,
                PosisiPem = dto.PosisiPem,
                KategoriDetail = dto.KategoriDetail,
                Komitmen = dto.Komitmen,
                TargetSelesai = dto.TargetSelesai,
                TanggalSelesai = dto.TanggalSelesai,
                TanggalAwal = dto.TanggalAwal,
                TanggalAkhir = dto.TanggalAkhir,
                Jenis = dto.Jenis,
                Kategori = dto.Kategori,
                Keterangan = dto.Keterangan,

                // BaseEntity Properties
                StatusData = dto.StatusData,
                StatusApproval = dto.StatusApproval,
                CreatedDate = dto.CreatedDate ?? DateTime.UtcNow,
                CreatedBy = dto.CreatedBy,
                ModifiedDate = dto.ModifiedDate,
                ModifiedBy = dto.ModifiedBy,
                ApprovedDate = dto.ApprovedDate,
                ApprovedBy = dto.ApprovedBy
            };
        }

        /// <summary>
        /// Helper untuk update data pada Entity yang di-track oleh EF Core.
        /// Memastikan CreatedBy & CreatedDate asli tidak tertimpa/hilang.
        /// </summary>
        public static void UpdateFromDto(this DaftarPemeriksaanEntity entity, DaftarPemeriksaanDto dto, string modifiedBy)
        {
            entity.Idp = dto.Idp;
            entity.Nok = dto.Nok;
            entity.PosisiPem = dto.PosisiPem;
            entity.KategoriDetail = dto.KategoriDetail;
            entity.Komitmen = dto.Komitmen;
            entity.TargetSelesai = dto.TargetSelesai;
            entity.TanggalSelesai = dto.TanggalSelesai;
            entity.TanggalAwal = dto.TanggalAwal;
            entity.TanggalAkhir = dto.TanggalAkhir;
            entity.Jenis = dto.Jenis;
            entity.Kategori = dto.Kategori;
            entity.Keterangan = dto.Keterangan;

            // Jejak Audit
            entity.StatusData = dto.StatusData;
            entity.StatusApproval = dto.StatusApproval;
            entity.ModifiedBy = modifiedBy;
            entity.ModifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Mapping untuk List/Koleksi secara efisien.
        /// </summary>
        public static List<DaftarPemeriksaanDto> ToDtoList(this IEnumerable<DaftarPemeriksaanEntity>? entities)
        {
            if (entities is null) return [];

            return entities.Select(e => e.ToDto()).ToList();
        }



        /// <summary>
        /// Mengubah Entity ke DTO secara murni (Type-safe, 0% overhead AutoMapper/Reflection).
        /// </summary>
        public static KomitmenJatuhTempoDuaBulanKedepanDto ToDto(this KomitmenJatuhTempoDuaBulanKedepanEntity? entity)
        {
            if (entity is null) return null!;

            return new KomitmenJatuhTempoDuaBulanKedepanDto
            {
                // Core Properties
                Idk = entity.Idk,
                Idp = entity.Idp,
                Nok = entity.Nok,
                PosisiPem = entity.PosisiPem,
                KategoriDetail = entity.KategoriDetail,
                Komitmen = entity.Komitmen,
                TargetSelesai = entity.TargetSelesai,
                TanggalSelesai = entity.TanggalSelesai,
                TanggalAwal = entity.TanggalAwal,
                TanggalAkhir = entity.TanggalAkhir,
                Jenis = entity.Jenis,
                Kategori = entity.Kategori,
                Keterangan = entity.Keterangan,

                // BaseEntity Properties (Audit & Status)
                StatusData = entity.StatusData,
                StatusApproval = entity.StatusApproval,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                ModifiedDate = entity.ModifiedDate,
                ModifiedBy = entity.ModifiedBy,
                ApprovedDate = entity.ApprovedDate,
                ApprovedBy = entity.ApprovedBy
            };
        }

        /// <summary>
        /// Mengubah DTO ke Entity (Sangat cocok untuk skenario Insert/Create baru).
        /// </summary>
        public static KomitmenJatuhTempoDuaBulanKedepanEntity ToEntity(this KomitmenJatuhTempoDuaBulanKedepanDto? dto)
        {
            if (dto is null) return null!;

            return new KomitmenJatuhTempoDuaBulanKedepanEntity
            {
                Idk = dto.Idk,
                Idp = dto.Idp,
                Nok = dto.Nok,
                PosisiPem = dto.PosisiPem,
                KategoriDetail = dto.KategoriDetail,
                Komitmen = dto.Komitmen,
                TargetSelesai = dto.TargetSelesai,
                TanggalSelesai = dto.TanggalSelesai,
                TanggalAwal = dto.TanggalAwal,
                TanggalAkhir = dto.TanggalAkhir,
                Jenis = dto.Jenis,
                Kategori = dto.Kategori,
                Keterangan = dto.Keterangan,

                // BaseEntity Properties
                StatusData = dto.StatusData,
                StatusApproval = dto.StatusApproval,
                CreatedDate = dto.CreatedDate ?? DateTime.UtcNow,
                CreatedBy = dto.CreatedBy,
                ModifiedDate = dto.ModifiedDate,
                ModifiedBy = dto.ModifiedBy,
                ApprovedDate = dto.ApprovedDate,
                ApprovedBy = dto.ApprovedBy
            };
        }

        /// <summary>
        /// Helper untuk update data pada Entity yang di-track oleh EF Core.
        /// Memastikan CreatedBy & CreatedDate asli tidak tertimpa/hilang.
        /// </summary>
        public static void UpdateFromDto(
            this KomitmenJatuhTempoDuaBulanKedepanEntity entity,
            KomitmenJatuhTempoDuaBulanKedepanDto dto,
            string modifiedBy)
        {
            entity.Idp = dto.Idp;
            entity.Nok = dto.Nok;
            entity.PosisiPem = dto.PosisiPem;
            entity.KategoriDetail = dto.KategoriDetail;
            entity.Komitmen = dto.Komitmen;
            entity.TargetSelesai = dto.TargetSelesai;
            entity.TanggalSelesai = dto.TanggalSelesai;
            entity.TanggalAwal = dto.TanggalAwal;
            entity.TanggalAkhir = dto.TanggalAkhir;
            entity.Jenis = dto.Jenis;
            entity.Kategori = dto.Kategori;
            entity.Keterangan = dto.Keterangan;

            // Jejak Audit
            entity.StatusData = dto.StatusData;
            entity.StatusApproval = dto.StatusApproval;
            entity.ModifiedBy = modifiedBy;
            entity.ModifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Mapping untuk List/Koleksi secara efisien.
        /// </summary>
        public static List<KomitmenJatuhTempoDuaBulanKedepanDto> ToDtoList(
            this IEnumerable<KomitmenJatuhTempoDuaBulanKedepanEntity>? entities)
        {
            if (entities is null) return [];

            return entities.Select(e => e.ToDto()).ToList();
        }
        /// <summary>
        /// Mengubah Entity ke DTO secara murni (Type-safe, 0% overhead AutoMapper/Reflection).
        /// </summary>
        public static KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto ToDto(
            this KomitmenJatuhTempoTetapiBelumSelesaiKpwdnEntity? entity)
        {
            if (entity is null) return null!;

            return new KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto
            {
                // Core Properties
                Idk = entity.Idk,
                Idp = entity.Idp,
                Nok = entity.Nok,
                PosisiPem = entity.PosisiPem,
                KategoriDetail = entity.KategoriDetail,
                Komitmen = entity.Komitmen,
                TargetSelesai = entity.TargetSelesai,
                TanggalSelesai = entity.TanggalSelesai,
                TanggalAwal = entity.TanggalAwal,
                TanggalAkhir = entity.TanggalAkhir,
                Jenis = entity.Jenis,
                Kategori = entity.Kategori,
                Keterangan = entity.Keterangan,

                // BaseEntity Properties (Audit & Status)
                StatusData = entity.StatusData,
                StatusApproval = entity.StatusApproval,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                ModifiedDate = entity.ModifiedDate,
                ModifiedBy = entity.ModifiedBy,
                ApprovedDate = entity.ApprovedDate,
                ApprovedBy = entity.ApprovedBy
            };
        }

        /// <summary>
        /// Mengubah DTO ke Entity (Sangat cocok untuk skenario Insert/Create baru).
        /// </summary>
        public static KomitmenJatuhTempoTetapiBelumSelesaiKpwdnEntity ToEntity(
            this KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto? dto)
        {
            if (dto is null) return null!;

            return new KomitmenJatuhTempoTetapiBelumSelesaiKpwdnEntity
            {
                Idk = dto.Idk,
                Idp = dto.Idp,
                Nok = dto.Nok,
                PosisiPem = dto.PosisiPem,
                KategoriDetail = dto.KategoriDetail,
                Komitmen = dto.Komitmen,
                TargetSelesai = dto.TargetSelesai,
                TanggalSelesai = dto.TanggalSelesai,
                TanggalAwal = dto.TanggalAwal,
                TanggalAkhir = dto.TanggalAkhir,
                Jenis = dto.Jenis,
                Kategori = dto.Kategori,
                Keterangan = dto.Keterangan,

                // BaseEntity Properties
                StatusData = dto.StatusData,
                StatusApproval = dto.StatusApproval,
                CreatedDate = dto.CreatedDate ?? DateTime.UtcNow,
                CreatedBy = dto.CreatedBy,
                ModifiedDate = dto.ModifiedDate,
                ModifiedBy = dto.ModifiedBy,
                ApprovedDate = dto.ApprovedDate,
                ApprovedBy = dto.ApprovedBy
            };
        }

        /// <summary>
        /// Helper untuk update data pada Entity yang di-track oleh EF Core.
        /// Memastikan CreatedBy & CreatedDate asli tidak tertimpa/hilang.
        /// </summary>
        public static void UpdateFromDto(
            this KomitmenJatuhTempoTetapiBelumSelesaiKpwdnEntity entity,
            KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto dto,
            string modifiedBy)
        {
            entity.Idp = dto.Idp;
            entity.Nok = dto.Nok;
            entity.PosisiPem = dto.PosisiPem;
            entity.KategoriDetail = dto.KategoriDetail;
            entity.Komitmen = dto.Komitmen;
            entity.TargetSelesai = dto.TargetSelesai;
            entity.TanggalSelesai = dto.TanggalSelesai;
            entity.TanggalAwal = dto.TanggalAwal;
            entity.TanggalAkhir = dto.TanggalAkhir;
            entity.Jenis = dto.Jenis;
            entity.Kategori = dto.Kategori;
            entity.Keterangan = dto.Keterangan;

            // Jejak Audit
            entity.StatusData = dto.StatusData;
            entity.StatusApproval = dto.StatusApproval;
            entity.ModifiedBy = modifiedBy;
            entity.ModifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Mapping untuk List/Koleksi secara efisien.
        /// </summary>
        public static List<KomitmenJatuhTempoTetapiBelumSelesaikpwdnDto> ToDtoList(
            this IEnumerable<KomitmenJatuhTempoTetapiBelumSelesaiKpwdnEntity>? entities)
        {
            if (entities is null) return [];

            return entities.Select(e => e.ToDto()).ToList();
        }

        /// <summary>
        /// Mengubah Entity ke DTO secara murni (Type-safe, 0% overhead AutoMapper/Reflection).
        /// </summary>
        public static KomitmenYangSelesaiLebihCepatDto ToDto(
            this KomitmenYangSelesaiLebihCepatEntity? entity)
        {
            if (entity is null) return null!;

            return new KomitmenYangSelesaiLebihCepatDto
            {
                // Core Properties
                Idk = entity.Idk,
                Idp = entity.Idp,
                Nok = entity.Nok,
                PosisiPem = entity.PosisiPem,
                KategoriDetail = entity.KategoriDetail,
                Komitmen = entity.Komitmen,
                TargetSelesai = entity.TargetSelesai,
                TanggalSelesai = entity.TanggalSelesai,
                TanggalAwal = entity.TanggalAwal,
                TanggalAkhir = entity.TanggalAkhir,
                Jenis = entity.Jenis,
                Kategori = entity.Kategori,
                Keterangan = entity.Keterangan,

                // BaseEntity Properties (Audit & Status)
                StatusData = entity.StatusData,
                StatusApproval = entity.StatusApproval,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                ModifiedDate = entity.ModifiedDate,
                ModifiedBy = entity.ModifiedBy,
                ApprovedDate = entity.ApprovedDate,
                ApprovedBy = entity.ApprovedBy
            };
        }

        /// <summary>
        /// Mengubah DTO ke Entity (Sangat cocok untuk skenario Insert/Create baru).
        /// </summary>
        public static KomitmenYangSelesaiLebihCepatEntity ToEntity(
            this KomitmenYangSelesaiLebihCepatDto? dto)
        {
            if (dto is null) return null!;

            return new KomitmenYangSelesaiLebihCepatEntity
            {
                Idk = dto.Idk,
                Idp = dto.Idp,
                Nok = dto.Nok,
                PosisiPem = dto.PosisiPem,
                KategoriDetail = dto.KategoriDetail,
                Komitmen = dto.Komitmen,
                TargetSelesai = dto.TargetSelesai,
                TanggalSelesai = dto.TanggalSelesai,
                TanggalAwal = dto.TanggalAwal,
                TanggalAkhir = dto.TanggalAkhir,
                Jenis = dto.Jenis,
                Kategori = dto.Kategori,
                Keterangan = dto.Keterangan,

                // BaseEntity Properties
                StatusData = dto.StatusData,
                StatusApproval = dto.StatusApproval,
                CreatedDate = dto.CreatedDate ?? DateTime.UtcNow,
                CreatedBy = dto.CreatedBy,
                ModifiedDate = dto.ModifiedDate,
                ModifiedBy = dto.ModifiedBy,
                ApprovedDate = dto.ApprovedDate,
                ApprovedBy = dto.ApprovedBy
            };
        }

        /// <summary>
        /// Helper untuk update data pada Entity yang di-track oleh EF Core.
        /// Memastikan CreatedBy & CreatedDate asli tidak tertimpa/hilang.
        /// </summary>
        public static void UpdateFromDto(
            this KomitmenYangSelesaiLebihCepatEntity entity,
            KomitmenYangSelesaiLebihCepatDto dto,
            string modifiedBy)
        {
            entity.Idp = dto.Idp;
            entity.Nok = dto.Nok;
            entity.PosisiPem = dto.PosisiPem;
            entity.KategoriDetail = dto.KategoriDetail;
            entity.Komitmen = dto.Komitmen;
            entity.TargetSelesai = dto.TargetSelesai;
            entity.TanggalSelesai = dto.TanggalSelesai;
            entity.TanggalAwal = dto.TanggalAwal;
            entity.TanggalAkhir = dto.TanggalAkhir;
            entity.Jenis = dto.Jenis;
            entity.Kategori = dto.Kategori;
            entity.Keterangan = dto.Keterangan;

            // Jejak Audit
            entity.StatusData = dto.StatusData;
            entity.StatusApproval = dto.StatusApproval;
            entity.ModifiedBy = modifiedBy;
            entity.ModifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Mapping untuk List/Koleksi secara efisien.
        /// </summary>
        public static List<KomitmenYangSelesaiLebihCepatDto> ToDtoList(
            this IEnumerable<KomitmenYangSelesaiLebihCepatEntity>? entities)
        {
            if (entities is null) return [];

            return entities.Select(e => e.ToDto()).ToList();
        }
        /// <summary>
        /// Mengubah Entity ke DTO secara murni (Type-safe, 0% overhead AutoMapper/Reflection).
        /// </summary>
        public static KomitmenYangSelesaiDitindaklanjutiKpwdnDto ToDto(
            this KomitmenYangSelesaiDitindaklanjutiKpwdnEntity? entity)
        {
            if (entity is null) return null!;

            return new KomitmenYangSelesaiDitindaklanjutiKpwdnDto
            {
                // Core Properties
                Idk = entity.Idk,
                Idp = entity.Idp,
                Nok = entity.Nok,
                PosisiPem = entity.PosisiPem,
                KategoriDetail = entity.KategoriDetail,
                Komitmen = entity.Komitmen,
                TargetSelesai = entity.TargetSelesai,
                TanggalSelesai = entity.TanggalSelesai,
                TanggalAwal = entity.TanggalAwal,
                TanggalAkhir = entity.TanggalAkhir,
                Jenis = entity.Jenis,
                Kategori = entity.Kategori,
                Keterangan = entity.Keterangan,

                // BaseEntity Properties (Audit & Status)
                StatusData = entity.StatusData,
                StatusApproval = entity.StatusApproval,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                ModifiedDate = entity.ModifiedDate,
                ModifiedBy = entity.ModifiedBy,
                ApprovedDate = entity.ApprovedDate,
                ApprovedBy = entity.ApprovedBy
            };
        }

        /// <summary>
        /// Mengubah DTO ke Entity (Sangat cocok untuk skenario Insert/Create baru).
        /// </summary>
        public static KomitmenYangSelesaiDitindaklanjutiKpwdnEntity ToEntity(
            this KomitmenYangSelesaiDitindaklanjutiKpwdnDto? dto)
        {
            if (dto is null) return null!;

            return new KomitmenYangSelesaiDitindaklanjutiKpwdnEntity
            {
                Idk = dto.Idk,
                Idp = dto.Idp,
                Nok = dto.Nok,
                PosisiPem = dto.PosisiPem,
                KategoriDetail = dto.KategoriDetail,
                Komitmen = dto.Komitmen,
                TargetSelesai = dto.TargetSelesai,
                TanggalSelesai = dto.TanggalSelesai,
                TanggalAwal = dto.TanggalAwal,
                TanggalAkhir = dto.TanggalAkhir,
                Jenis = dto.Jenis,
                Kategori = dto.Kategori,
                Keterangan = dto.Keterangan,

                // BaseEntity Properties
                StatusData = dto.StatusData,
                StatusApproval = dto.StatusApproval,
                CreatedDate = dto.CreatedDate ?? DateTime.UtcNow,
                CreatedBy = dto.CreatedBy,
                ModifiedDate = dto.ModifiedDate,
                ModifiedBy = dto.ModifiedBy,
                ApprovedDate = dto.ApprovedDate,
                ApprovedBy = dto.ApprovedBy
            };
        }

        /// <summary>
        /// Helper untuk update data pada Entity yang di-track oleh EF Core.
        /// Memastikan CreatedBy & CreatedDate asli tidak tertimpa/hilang.
        /// </summary>
        public static void UpdateFromDto(
            this KomitmenYangSelesaiDitindaklanjutiKpwdnEntity entity,
            KomitmenYangSelesaiDitindaklanjutiKpwdnDto dto,
            string modifiedBy)
        {
            entity.Idp = dto.Idp;
            entity.Nok = dto.Nok;
            entity.PosisiPem = dto.PosisiPem;
            entity.KategoriDetail = dto.KategoriDetail;
            entity.Komitmen = dto.Komitmen;
            entity.TargetSelesai = dto.TargetSelesai;
            entity.TanggalSelesai = dto.TanggalSelesai;
            entity.TanggalAwal = dto.TanggalAwal;
            entity.TanggalAkhir = dto.TanggalAkhir;
            entity.Jenis = dto.Jenis;
            entity.Kategori = dto.Kategori;
            entity.Keterangan = dto.Keterangan;

            // Jejak Audit
            entity.StatusData = dto.StatusData;
            entity.StatusApproval = dto.StatusApproval;
            entity.ModifiedBy = modifiedBy;
            entity.ModifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Mapping untuk List/Koleksi secara efisien.
        /// </summary>
        public static List<KomitmenYangSelesaiDitindaklanjutiKpwdnDto> ToDtoList(
            this IEnumerable<KomitmenYangSelesaiDitindaklanjutiKpwdnEntity>? entities)
        {
            if (entities is null) return [];

            return entities.Select(e => e.ToDto()).ToList();
        }
        /// <summary>
        /// Mengubah Entity ke DTO secara murni (Type-safe, 0% overhead AutoMapper/Reflection).
        /// </summary>
        public static KomitmenYangTelahSelesaiDto ToDto(this KomitmenYangSelesaiEntity? entity)
        {
            if (entity is null) return null!;

            return new KomitmenYangTelahSelesaiDto
            {
                // Core Properties
                Idk = entity.Idk,
                Idp = entity.Idp,
                Nok = entity.Nok,
                PosisiPem = entity.PosisiPem,
                KategoriDetail = entity.KategoriDetail,
                Komitmen = entity.Komitmen,
                TargetSelesai = entity.TargetSelesai,
                TanggalSelesai = entity.TanggalSelesai,
                TanggalAwal = entity.TanggalAwal,
                TanggalAkhir = entity.TanggalAkhir,
                Jenis = entity.Jenis,
                Kategori = entity.Kategori,
                Keterangan = entity.Keterangan,

                // BaseEntity Properties (Audit & Status)
                StatusData = entity.StatusData,
                StatusApproval = entity.StatusApproval,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                ModifiedDate = entity.ModifiedDate,
                ModifiedBy = entity.ModifiedBy,
                ApprovedDate = entity.ApprovedDate,
                ApprovedBy = entity.ApprovedBy
            };
        }

        /// <summary>
        /// Mengubah DTO ke Entity (Sangat cocok untuk skenario Insert/Create baru).
        /// </summary>
        public static KomitmenYangSelesaiEntity ToEntity(this KomitmenYangTelahSelesaiDto? dto)
        {
            if (dto is null) return null!;

            return new KomitmenYangSelesaiEntity
            {
                Idk = dto.Idk,
                Idp = dto.Idp,
                Nok = dto.Nok,
                PosisiPem = dto.PosisiPem,
                KategoriDetail = dto.KategoriDetail,
                Komitmen = dto.Komitmen,
                TargetSelesai = dto.TargetSelesai,
                TanggalSelesai = dto.TanggalSelesai,
                TanggalAwal = dto.TanggalAwal,
                TanggalAkhir = dto.TanggalAkhir,
                Jenis = dto.Jenis,
                Kategori = dto.Kategori,
                Keterangan = dto.Keterangan,

                // BaseEntity Properties
                StatusData = dto.StatusData,
                StatusApproval = dto.StatusApproval,
                CreatedDate = dto.CreatedDate ?? DateTime.UtcNow,
                CreatedBy = dto.CreatedBy,
                ModifiedDate = dto.ModifiedDate,
                ModifiedBy = dto.ModifiedBy,
                ApprovedDate = dto.ApprovedDate,
                ApprovedBy = dto.ApprovedBy
            };
        }

        /// <summary>
        /// Helper untuk update data pada Entity yang di-track oleh EF Core.
        /// Memastikan CreatedBy & CreatedDate asli tidak tertimpa/hilang.
        /// </summary>
        public static void UpdateFromDto(
            this KomitmenYangSelesaiEntity entity,
            KomitmenYangTelahSelesaiDto dto,
            string modifiedBy)
        {
            entity.Idp = dto.Idp;
            entity.Nok = dto.Nok;
            entity.PosisiPem = dto.PosisiPem;
            entity.KategoriDetail = dto.KategoriDetail;
            entity.Komitmen = dto.Komitmen;
            entity.TargetSelesai = dto.TargetSelesai;
            entity.TanggalSelesai = dto.TanggalSelesai;
            entity.TanggalAwal = dto.TanggalAwal;
            entity.TanggalAkhir = dto.TanggalAkhir;
            entity.Jenis = dto.Jenis;
            entity.Kategori = dto.Kategori;
            entity.Keterangan = dto.Keterangan;

            // Jejak Audit
            entity.StatusData = dto.StatusData;
            entity.StatusApproval = dto.StatusApproval;
            entity.ModifiedBy = modifiedBy;
            entity.ModifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Mapping untuk List/Koleksi secara efisien.
        /// </summary>
        public static List<KomitmenYangTelahSelesaiDto> ToDtoList(
            this IEnumerable<KomitmenYangSelesaiEntity>? entities)
        {
            if (entities is null) return [];

            return entities.Select(e => e.ToDto()).ToList();
        }

        /// <summary>
        /// Mengubah Entity ke DTO secara murni (Type-safe, 0% overhead AutoMapper/Reflection).
        /// </summary>
        public static PemeriksaanBelumSelesaiDto ToDto(this PemeriksaanBelumSelesaiEntity? entity)
        {
            if (entity is null) return null!;

            return new PemeriksaanBelumSelesaiDto
            {
                // Core Properties
                Idk = entity.Idk,
                Idp = entity.Idp,
                Nok = entity.Nok,
                PosisiPem = entity.PosisiPem,
                KategoriDetail = entity.KategoriDetail,
                Komitmen = entity.Komitmen,
                TargetSelesai = entity.TargetSelesai,
                TanggalSelesai = entity.TanggalSelesai,
                TanggalAwal = entity.TanggalAwal,
                TanggalAkhir = entity.TanggalAkhir,
                Jenis = entity.Jenis,
                Kategori = entity.Kategori,
                Keterangan = entity.Keterangan,

                // BaseEntity Properties (Audit & Status)
                StatusData = entity.StatusData,
                StatusApproval = entity.StatusApproval,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                ModifiedDate = entity.ModifiedDate,
                ModifiedBy = entity.ModifiedBy,
                ApprovedDate = entity.ApprovedDate,
                ApprovedBy = entity.ApprovedBy
            };
        }

        /// <summary>
        /// Mengubah DTO ke Entity (Sangat cocok untuk skenario Insert/Create baru).
        /// </summary>
        public static PemeriksaanBelumSelesaiEntity ToEntity(this PemeriksaanBelumSelesaiDto? dto)
        {
            if (dto is null) return null!;

            return new PemeriksaanBelumSelesaiEntity
            {
                Idk = dto.Idk,
                Idp = dto.Idp,
                Nok = dto.Nok,
                PosisiPem = dto.PosisiPem,
                KategoriDetail = dto.KategoriDetail,
                Komitmen = dto.Komitmen,
                TargetSelesai = dto.TargetSelesai,
                TanggalSelesai = dto.TanggalSelesai,
                TanggalAwal = dto.TanggalAwal,
                TanggalAkhir = dto.TanggalAkhir,
                Jenis = dto.Jenis,
                Kategori = dto.Kategori,
                Keterangan = dto.Keterangan,

                // BaseEntity Properties
                StatusData = dto.StatusData,
                StatusApproval = dto.StatusApproval,
                CreatedDate = dto.CreatedDate ?? DateTime.UtcNow,
                CreatedBy = dto.CreatedBy,
                ModifiedDate = dto.ModifiedDate,
                ModifiedBy = dto.ModifiedBy,
                ApprovedDate = dto.ApprovedDate,
                ApprovedBy = dto.ApprovedBy
            };
        }

        /// <summary>
        /// Helper untuk update data pada Entity yang di-track oleh EF Core.
        /// Memastikan CreatedBy & CreatedDate asli tidak tertimpa/hilang.
        /// </summary>
        public static void UpdateFromDto(
            this PemeriksaanBelumSelesaiEntity entity,
            PemeriksaanBelumSelesaiDto dto,
            string modifiedBy)
        {
            entity.Idp = dto.Idp;
            entity.Nok = dto.Nok;
            entity.PosisiPem = dto.PosisiPem;
            entity.KategoriDetail = dto.KategoriDetail;
            entity.Komitmen = dto.Komitmen;
            entity.TargetSelesai = dto.TargetSelesai;
            entity.TanggalSelesai = dto.TanggalSelesai;
            entity.TanggalAwal = dto.TanggalAwal;
            entity.TanggalAkhir = dto.TanggalAkhir;
            entity.Jenis = dto.Jenis;
            entity.Kategori = dto.Kategori;
            entity.Keterangan = dto.Keterangan;

            // Jejak Audit
            entity.StatusData = dto.StatusData;
            entity.StatusApproval = dto.StatusApproval;
            entity.ModifiedBy = modifiedBy;
            entity.ModifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Mapping untuk List/Koleksi secara efisien.
        /// </summary>
        public static List<PemeriksaanBelumSelesaiDto> ToDtoList(
            this IEnumerable<PemeriksaanBelumSelesaiEntity>? entities)
        {
            if (entities is null) return [];

            return entities.Select(e => e.ToDto()).ToList();
        }

        /// <summary>
        /// Mengubah Entity ke DTO secara murni (Type-safe, 0% overhead AutoMapper/Reflection).
        /// </summary>
        public static PemeriksaanSelesaiKpwdnDto ToDto(this PemeriksaanSelesaiKpwdnEntity? entity)
        {
            if (entity is null) return null!;

            return new PemeriksaanSelesaiKpwdnDto
            {
                // Core Properties
                Idk = entity.Idk,
                Idp = entity.Idp,
                Nok = entity.Nok,
                PosisiPem = entity.PosisiPem,
                KategoriDetail = entity.KategoriDetail,
                Komitmen = entity.Komitmen,
                TargetSelesai = entity.TargetSelesai,
                TanggalSelesai = entity.TanggalSelesai,
                TanggalAwal = entity.TanggalAwal,
                TanggalAkhir = entity.TanggalAkhir,
                Jenis = entity.Jenis,
                Kategori = entity.Kategori,
                Keterangan = entity.Keterangan,

                // BaseEntity Properties (Audit & Status)
                StatusData = entity.StatusData,
                StatusApproval = entity.StatusApproval,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                ModifiedDate = entity.ModifiedDate,
                ModifiedBy = entity.ModifiedBy,
                ApprovedDate = entity.ApprovedDate,
                ApprovedBy = entity.ApprovedBy
            };
        }

        /// <summary>
        /// Mengubah DTO ke Entity (Sangat cocok untuk skenario Insert/Create baru).
        /// </summary>
        public static PemeriksaanSelesaiKpwdnEntity ToEntity(this PemeriksaanSelesaiKpwdnDto? dto)
        {
            if (dto is null) return null!;

            return new PemeriksaanSelesaiKpwdnEntity
            {
                Idk = dto.Idk,
                Idp = dto.Idp,
                Nok = dto.Nok,
                PosisiPem = dto.PosisiPem,
                KategoriDetail = dto.KategoriDetail,
                Komitmen = dto.Komitmen,
                TargetSelesai = dto.TargetSelesai,
                TanggalSelesai = dto.TanggalSelesai,
                TanggalAwal = dto.TanggalAwal,
                TanggalAkhir = dto.TanggalAkhir,
                Jenis = dto.Jenis,
                Kategori = dto.Kategori,
                Keterangan = dto.Keterangan,

                // BaseEntity Properties
                StatusData = dto.StatusData,
                StatusApproval = dto.StatusApproval,
                CreatedDate = dto.CreatedDate ?? DateTime.UtcNow,
                CreatedBy = dto.CreatedBy,
                ModifiedDate = dto.ModifiedDate,
                ModifiedBy = dto.ModifiedBy,
                ApprovedDate = dto.ApprovedDate,
                ApprovedBy = dto.ApprovedBy
            };
        }

        /// <summary>
        /// Helper untuk update data pada Entity yang di-track oleh EF Core.
        /// Memastikan CreatedBy & CreatedDate asli tidak tertimpa/hilang.
        /// </summary>
        public static void UpdateFromDto(
            this PemeriksaanSelesaiKpwdnEntity entity,
            PemeriksaanSelesaiKpwdnDto dto,
            string modifiedBy)
        {
            entity.Idp = dto.Idp;
            entity.Nok = dto.Nok;
            entity.PosisiPem = dto.PosisiPem;
            entity.KategoriDetail = dto.KategoriDetail;
            entity.Komitmen = dto.Komitmen;
            entity.TargetSelesai = dto.TargetSelesai;
            entity.TanggalSelesai = dto.TanggalSelesai;
            entity.TanggalAwal = dto.TanggalAwal;
            entity.TanggalAkhir = dto.TanggalAkhir;
            entity.Jenis = dto.Jenis;
            entity.Kategori = dto.Kategori;
            entity.Keterangan = dto.Keterangan;

            // Jejak Audit
            entity.StatusData = dto.StatusData;
            entity.StatusApproval = dto.StatusApproval;
            entity.ModifiedBy = modifiedBy;
            entity.ModifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Mengubah RekapKomitmenTidakTerkaitIkuOnlineEntity ke RekapKomitmenTidakTerkaitIkuOnlineDto.
        /// </summary>
        public static RekapKomitmenDto ToDto(this RekapKomitmenTidakTerkaitIkuOnlineEntity? entity)
        {
            if (entity is null) return null!;

            return new RekapKomitmenDto
            {
                // Core Properties
                Idk = entity.Idk,
                IdBidang = entity.IdBidang,
                BelumSelesai = entity.BelumSelesai,
                Selesai = entity.Selesai,
                Jumlah = entity.Jumlah,
                Pencapaian = entity.Pencapaian,

                // BaseEntity Properties
                StatusData = entity.StatusData,
                StatusApproval = entity.StatusApproval,
                CreatedDate = entity.CreatedDate,
                CreatedBy = entity.CreatedBy,
                ModifiedDate = entity.ModifiedDate,
                ModifiedBy = entity.ModifiedBy,
                ApprovedDate = entity.ApprovedDate,
                ApprovedBy = entity.ApprovedBy
            };
        }

        /// <summary>
        /// Mengubah RekapKomitmenTidakTerkaitIkuOnlineDto ke RekapKomitmenTidakTerkaitIkuOnlineEntity (Cocok untuk Insert / Create).
        /// </summary>
        public static RekapKomitmenTidakTerkaitIkuOnlineEntity ToEntity(this RekapKomitmenDto? dto)
        {
            if (dto is null) return null!;

            return new RekapKomitmenTidakTerkaitIkuOnlineEntity
            {
                // Core Properties
                Idk = dto.Idk,
                IdBidang = dto.IdBidang,
                BelumSelesai = dto.BelumSelesai,
                Selesai = dto.Selesai,
                Jumlah = dto.Jumlah,
                Pencapaian = dto.Pencapaian,

                // BaseEntity Properties
                StatusData = dto.StatusData,
                StatusApproval = dto.StatusApproval,
                CreatedDate = dto.CreatedDate ?? DateTime.UtcNow,
                CreatedBy = dto.CreatedBy,
                ModifiedDate = dto.ModifiedDate,
                ModifiedBy = dto.ModifiedBy,
                ApprovedDate = dto.ApprovedDate,
                ApprovedBy = dto.ApprovedBy
            };
        }

        /// <summary>
        /// Mengubah List RekapKomitmenTidakTerkaitIkuOnlineEntity ke List RekapKomitmenDto dengan aman & efisien.
        /// </summary>
        public static List<RekapKomitmenDto> ToDtoList(this IEnumerable<RekapKomitmenTidakTerkaitIkuOnlineEntity>? entities)
        {
            if (entities is null) return [];
            return entities.Select(e => e.ToDto()).ToList();
        }

        /// <summary>
        /// Mapping untuk List/Koleksi secara efisien.
        /// </summary>
        public static List<PemeriksaanSelesaiKpwdnDto> ToDtoList(
            this IEnumerable<PemeriksaanSelesaiKpwdnEntity>? entities)
        {
            if (entities is null) return [];

            return entities.Select(e => e.ToDto()).ToList();
        }
        // ── PemeriksaanKomitmen ──────────────────────────────────────────────
        // Mapping ditulis manual (bukan lewat ISimpleMapper reflection) karena ada
        // nested list (TimPemeriksa/KomitmenItems) dan field RealisasiPemeriksaan yang
        // dihitung, bukan disimpan di kolom.

        public static PemeriksaanKomitmenDto ToPemeriksaanKomitmenDto(PemeriksaanKomitmenEntity entity) => new()
        {
            Id = entity.Id,
            NomorPemeriksaan = entity.NomorPemeriksaan,
            BidangId = entity.BidangId,
            IkuOutcome = entity.IkuOutcome,
            JenisAuditeeId = entity.JenisAuditeeId,
            AuditeeId = entity.AuditeeId,
            ObjekPemeriksaanId = entity.ObjekPemeriksaanId,
            PosisiPemeriksaan = entity.PosisiPemeriksaan,
            DeskripsiPemeriksaan = entity.DeskripsiPemeriksaan,
            DivisiId = entity.DivisiId,
            TglEntryMeeting = entity.TglEntryMeeting,
            DurasiPemeriksaan = entity.DurasiPemeriksaan,
            TglExitMeeting = entity.TglExitMeeting,
            RealisasiPemeriksaan = ComputeRealisasiPemeriksaan(entity.TglEntryMeeting, entity.TglExitMeeting),
            Status = entity.Status,
            DokumenNama = entity.DokumenNama,
            TidakMemilikiKomitmen = entity.TidakMemilikiKomitmen,
            TimPemeriksa = entity.TimPemeriksa.Select(ToTimPemeriksaDto).ToList(),
            KomitmenList = entity.KomitmenItems.Select(ToKomitmenItemDto).ToList(),
            CreatedBy = entity.CreatedBy,
            CreatedDate = entity.CreatedDate,
            ModifiedBy = entity.ModifiedBy,
            ModifiedDate = entity.ModifiedDate,
        };

        public static TimPemeriksaDto ToTimPemeriksaDto(TimPemeriksaEntity entity) => new()
        {
            Id = entity.Id,
            Nip = entity.Nip,
            NamaPemeriksa = entity.NamaPemeriksa,
            Departemen = entity.Departemen,
            Jabatan = entity.Jabatan,
        };

        public static KomitmenItemDto ToKomitmenItemDto(KomitmenItemEntity entity) => new()
        {
            Id = entity.Id,
            NamaKomitmen = entity.NamaKomitmen,
            TargetSelesai = entity.TargetSelesai,
            Status = entity.Status,
            TanggalSelesai = entity.TanggalSelesai,
            Keterangan = entity.Keterangan,
        };

        public static int? ComputeRealisasiPemeriksaan(DateTime? entry, DateTime? exit)
        {
            if (entry is null || exit is null || exit < entry) return null;
            return (exit.Value.Date - entry.Value.Date).Days;
        }

        // Terapkan field skalar dari request ke entity yang sudah di-tracking (dipakai
        // baik untuk Create maupun Update).
        public static void ApplyPemeriksaanKomitmenRequest(PemeriksaanKomitmenEntity entity, PemeriksaanKomitmenRequestDto req)
        {
            entity.BidangId = req.BidangId;
            entity.IkuOutcome = req.IkuOutcome;
            entity.JenisAuditeeId = req.JenisAuditeeId;
            entity.AuditeeId = req.AuditeeId;
            entity.ObjekPemeriksaanId = req.ObjekPemeriksaanId;
            entity.PosisiPemeriksaan = req.PosisiPemeriksaan;
            entity.DeskripsiPemeriksaan = req.DeskripsiPemeriksaan;
            entity.DivisiId = req.DivisiId;
            entity.TglEntryMeeting = req.TglEntryMeeting;
            entity.DurasiPemeriksaan = req.DurasiPemeriksaan;
            entity.TglExitMeeting = req.TglExitMeeting;
            entity.Status = req.Status;
            entity.DokumenNama = req.DokumenNama;
            entity.TidakMemilikiKomitmen = req.TidakMemilikiKomitmen;
        }

        // Baris dengan NamaPemeriksa kosong dibuang — baris terakhir yang masih kosong
        // dipakai UI sebagai baris "tambah baru" (lihat komentar di TimPemeriksaRequestDto
        // pada PemeriksaanKomitmenRequestDto). Tim Pemeriksa tidak punya identitas per-baris
        // di request, jadi selalu full-replace (Id baru tiap kali), sama seperti dummy store.
        public static List<TimPemeriksaEntity> ToTimPemeriksaEntities(List<TimPemeriksaRequestDto>? items, Guid pemeriksaanKomitmenId)
        {
            if (items is null || items.Count == 0) return [];

            return items
                .Where(x => !string.IsNullOrWhiteSpace(x.NamaPemeriksa))
                .Select(x => new TimPemeriksaEntity
                {
                    Id = Guid.NewGuid(),
                    PemeriksaanKomitmenId = pemeriksaanKomitmenId,
                    PemeriksaId = x.PemeriksaId,
                    Nip = x.Nip,
                    NamaPemeriksa = x.NamaPemeriksa,
                    Departemen = x.Departemen,
                    Jabatan = x.Jabatan,
                })
                .ToList();
        }

        // Baris dengan NamaKomitmen kosong dibuang. Id dipertahankan bila request sudah
        // membawanya (dipakai saat Update untuk mencocokkan baris yang sudah ada — lihat
        // ApplyKomitmenItemRequest), baru dibuatkan Id kalau memang baris baru.
        public static List<KomitmenItemEntity> ToKomitmenItemEntities(List<KomitmenItemRequestDto>? items, Guid pemeriksaanKomitmenId)
        {
            if (items is null || items.Count == 0) return [];

            return items
                .Where(x => !string.IsNullOrWhiteSpace(x.NamaKomitmen))
                .Select(x => new KomitmenItemEntity
                {
                    Id = x.Id ?? Guid.NewGuid(),
                    PemeriksaanKomitmenId = pemeriksaanKomitmenId,
                    NamaKomitmen = x.NamaKomitmen,
                    TargetSelesai = x.TargetSelesai,
                    Status = string.IsNullOrWhiteSpace(x.Status) ? "Belum Selesai" : x.Status,
                    TanggalSelesai = x.TanggalSelesai,
                    Keterangan = x.Keterangan,
                })
                .ToList();
        }

        public static void ApplyKomitmenItemRequest(KomitmenItemEntity entity, KomitmenItemRequestDto req)
        {
            entity.NamaKomitmen = req.NamaKomitmen;
            entity.TargetSelesai = req.TargetSelesai;
            entity.Status = string.IsNullOrWhiteSpace(req.Status) ? "Belum Selesai" : req.Status;
            entity.TanggalSelesai = req.TanggalSelesai;
            entity.Keterangan = req.Keterangan;
        }
    }

}
