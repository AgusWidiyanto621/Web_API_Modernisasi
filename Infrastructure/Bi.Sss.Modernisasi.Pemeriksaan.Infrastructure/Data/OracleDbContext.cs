using System;
using System.Collections.Generic;
using System.Linq;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;


namespace Bi.Sss.Modernisasi.Pemeriksaan.Infrastructure.Data;

public partial class OracleDbContext : DbContext
{
    public OracleDbContext(DbContextOptions<OracleDbContext> options) : base(options) { }

    // entities
    public DbSet<LogAplikasiEntity> LogAPlikasi { get; set; }
    public DbSet<LogPenggunaEntity> LogPengguna { get; set; }
    public DbSet<PemeriksaanKomitmenEntity> PemeriksaanKomitmen { get; set; }
    public DbSet<TimPemeriksaEntity> PemeriksaanTim { get; set; }
    public DbSet<KomitmenItemEntity> PemeriksaanKomitmenItem { get; set; }
    public DbSet<DaftarPemeriksaanEntity> DaftarPemeriksaans { get; set; }
    public DbSet<DaftarKomitmenKpwdnEntity> DaftarKomitemenKpwdns { get; set; }
    public DbSet<GrafikEntity> Grafiks { get; set; }
    public DbSet<KomitmenJatuhTempoDuaBulanKedepanEntity> KomitmenJatuhTempoDuaBulanKedepans { get; set; }
    public DbSet<KomitmenJatuhTempoTetapiBelumSelesaiKpwdnEntity> KomitmenJatuhTempoTetapiBelumSelesaiKpwdns { get; set; }
    public DbSet<KomitmenYangSelesaiEntity> KomitmenYangSelesais { get; set; }
    public DbSet<KomitmenYangSelesaiDitindaklanjutiKpwdnEntity> KomitmenYangSelesaiDitindaklanjutiKpwdns { get; set; }
    public DbSet<KomitmenYangSelesaiLebihCepatEntity> KomitmenYangSelesaiLebihCepats { get; set; }
    public DbSet<AuditeeEntity> Auditees { get; set; }
    public DbSet<BidangEntity> Bidangs { get; set; }
    public DbSet<JenisAuditeeEntity> JenisAuditees { get; set; }
    public DbSet<LogAplikasiEntity> LogAplikasis { get; set; }
    public DbSet<LogPenggunaEntity> LogPenggunas { get; set; }
    public DbSet<ObjekPemeriksaanEntity> ObjekPemeriksaans { get; set; }
    public DbSet<PemeriksaanBelumSelesaiEntity> PemeriksaanBelumSelesais { get; set; }
    public DbSet<PemeriksaanSelesaiKpwdnEntity> PemeriksaanSelesaiKpwdns { get; set; }
    public DbSet<RekapKomitmenTidakTerkaitIkuOnlineEntity> RekapKomitmenTidakTerkaitIkuOnlines { get; set; }

    //// views
    //public DbSet<UserCustomModel>? UserCustomModel { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // entities
        modelBuilder.Entity<LogAplikasiEntity>(entity =>
        {
            entity.HasKey(o => new { o.Id });
        });

        modelBuilder.Entity<LogPenggunaEntity>(entity =>
        {
            entity.HasKey(o => new { o.Id });
        });

        // 1. Deklarasikan converter di atas
        var boolToNumberConverter = new ValueConverter<bool, int>(
            v => v ? 1 : 0,      // Dari C# bool ke Oracle NUMBER(1,0)
            v => v == 1          // Dari Oracle NUMBER(1,0) ke C# bool
        );

        var nullableBoolToNumberConverter = new ValueConverter<bool?, int?>(v => v.HasValue ? (v.Value ? 1 : 0) : null,
           v => v.HasValue ? v.Value == 1 : null);

        modelBuilder.Entity<PemeriksaanKomitmenEntity>(entity =>
        {
            entity.HasKey(o => new { o.Id });

            // Oracle SQL tidak punya tipe BOOLEAN (hanya PL/SQL) — tanpa converter ini,
            // ODP.NET mem-bind properti bool sebagai PL/SQL BOOLEAN dan Oracle menolak
            // dengan PLS-00382 "expression is of wrong type" saat dipakai di INSERT SQL biasa.
            entity.Property(x => x.IkuOutcome).HasConversion(boolToNumberConverter);
            entity.Property(x => x.TidakMemilikiKomitmen).HasConversion(boolToNumberConverter);

            entity.HasMany(x => x.TimPemeriksa)
                .WithOne(x => x.PemeriksaanKomitmen)
                .HasForeignKey(x => x.PemeriksaanKomitmenId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(x => x.KomitmenItems)
                .WithOne(x => x.PemeriksaanKomitmen)
                .HasForeignKey(x => x.PemeriksaanKomitmenId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TimPemeriksaEntity>(entity =>
        {
            entity.HasKey(o => new { o.Id });
        });

        modelBuilder.Entity<KomitmenItemEntity>(entity =>
        {
            entity.HasKey(o => new { o.Id });
        });


       
        // Fix: Oracle.EntityFrameworkCore 10 maps DateTime to TIMESTAMP by default.
        // OracleDataReader.GetDateTime() throws InvalidCastException on TIMESTAMP columns.
        // Force all DateTime properties to use Oracle DATE type.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties()
                .Where(p => p.ClrType == typeof(DateTime) || p.ClrType == typeof(DateTime?)))
            {
                property.SetColumnType("DATE");
            }
        }

        // entities
        modelBuilder.Entity<LogAplikasiEntity>(entity =>
        {
            entity.HasKey(o => new { o.Id });
        });

        modelBuilder.Entity<LogPenggunaEntity>(entity =>
        {
            entity.HasKey(o => new { o.Id });
        });

        modelBuilder.Entity<PemeriksaanKomitmenEntity>(entity =>
        {
            entity.HasKey(o => new { o.Id });

            // Oracle SQL tidak punya tipe BOOLEAN (hanya PL/SQL) — tanpa converter ini,
            // ODP.NET mem-bind properti bool sebagai PL/SQL BOOLEAN dan Oracle menolak
            // dengan PLS-00382 "expression is of wrong type" saat dipakai di INSERT SQL biasa.
            entity.Property(x => x.IkuOutcome).HasConversion(boolToNumberConverter);
            entity.Property(x => x.TidakMemilikiKomitmen).HasConversion(boolToNumberConverter);

            entity.HasMany(x => x.TimPemeriksa)
                .WithOne(x => x.PemeriksaanKomitmen)
                .HasForeignKey(x => x.PemeriksaanKomitmenId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(x => x.KomitmenItems)
                .WithOne(x => x.PemeriksaanKomitmen)
                .HasForeignKey(x => x.PemeriksaanKomitmenId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TimPemeriksaEntity>(entity =>
        {
            entity.HasKey(o => new { o.Id });
        });

        modelBuilder.Entity<KomitmenItemEntity>(entity =>
        {
            entity.HasKey(o => new { o.Id });
        });

        modelBuilder.Entity<KomitmenJatuhTempoTetapiBelumSelesaiKpwdnEntity>(entity =>
        {
            entity.HasKey(o => new { o.Idk });
        });

        modelBuilder.Entity<KomitmenYangSelesaiDitindaklanjutiKpwdnEntity>(entity =>
        {
            entity.HasKey(o => new { o.Idk });
        });

        //// views
        //modelBuilder.Entity<UserCustomModel>().HasNoKey();

        modelBuilder.Entity<DaftarKomitmenKpwdnEntity>(entity =>
        {
            entity.Property(e => e.Idk).HasDefaultValueSql("0 ");
            entity.Property(e => e.Idp).HasDefaultValueSql("0 ");
            entity.Property(e => e.Jenis).HasDefaultValueSql("'' ");
            entity.Property(e => e.Kategori).HasDefaultValueSql("'' ");
            entity.Property(e => e.KategoriDetail).HasDefaultValueSql("'' ");
            entity.Property(e => e.Keterangan).HasDefaultValueSql("'' ");
            entity.Property(e => e.Komitmen).HasDefaultValueSql("'' ");
            entity.Property(e => e.Nok).HasDefaultValueSql("0 ");
            entity.Property(e => e.TanggalAkhir).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TanggalAwal).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TanggalSelesai).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TargetSelesai).HasDefaultValueSql("TRUNC(SYSDATE)");
        });

        modelBuilder.Entity<DaftarPemeriksaanEntity>(entity =>
        {
            entity.Property(e => e.Idk).HasDefaultValueSql("0 ");
            entity.Property(e => e.Idp).HasDefaultValueSql("0 ");
            entity.Property(e => e.Jenis).HasDefaultValueSql("'' ");
            entity.Property(e => e.Kategori).HasDefaultValueSql("'' ");
            entity.Property(e => e.KategoriDetail).HasDefaultValueSql("'' ");
            entity.Property(e => e.Keterangan).HasDefaultValueSql("'' ");
            entity.Property(e => e.Komitmen).HasDefaultValueSql("'' ");
            entity.Property(e => e.Nok).HasDefaultValueSql("0 ");
            entity.Property(e => e.TanggalAkhir).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TanggalAwal).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TanggalSelesai).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TargetSelesai).HasDefaultValueSql("TRUNC(SYSDATE)");
        });

        modelBuilder.Entity<GrafikEntity>(entity =>
        {
            entity.Property(e => e.IdIku).HasDefaultValueSql("'' ");
            entity.Property(e => e.NamaIku).HasDefaultValueSql("'' ");
            entity.Property(e => e.IdDivisi).HasDefaultValueSql("'' ");
            entity.Property(e => e.NamaDivisi).HasDefaultValueSql("'' ");
            entity.Property(e => e.Bulan).HasDefaultValueSql("'' ");
            entity.Property(e => e.BelumSelesai).HasDefaultValueSql("0 ");
            entity.Property(e => e.Selesai).HasDefaultValueSql("0 ");
        });

        modelBuilder.Entity<KomitmenJatuhTempoDuaBulanKedepanEntity>(entity =>
        {
            entity.Property(e => e.Idk).HasDefaultValueSql("0 ");
            entity.Property(e => e.Idp).HasDefaultValueSql("0 ");
            entity.Property(e => e.Jenis).HasDefaultValueSql("'' ");
            entity.Property(e => e.Kategori).HasDefaultValueSql("'' ");
            entity.Property(e => e.KategoriDetail).HasDefaultValueSql("'' ");
            entity.Property(e => e.Keterangan).HasDefaultValueSql("'' ");
            entity.Property(e => e.Komitmen).HasDefaultValueSql("'' ");
            entity.Property(e => e.Nok).HasDefaultValueSql("0 ");
            entity.Property(e => e.TanggalAkhir).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TanggalAwal).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TanggalSelesai).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TargetSelesai).HasDefaultValueSql("TRUNC(SYSDATE)");
        });

        modelBuilder.Entity<KomitmenJatuhTempoTetapiBelumSelesaiKpwdnEntity>(entity =>
        {
            entity.Property(e => e.Idk).HasDefaultValueSql("0 ");
            entity.Property(e => e.Idp).HasDefaultValueSql("0 ");
            entity.Property(e => e.Jenis).HasDefaultValueSql("'' ");
            entity.Property(e => e.Kategori).HasDefaultValueSql("'' ");
            entity.Property(e => e.KategoriDetail).HasDefaultValueSql("'' ");
            entity.Property(e => e.Keterangan).HasDefaultValueSql("'' ");
            entity.Property(e => e.Komitmen).HasDefaultValueSql("'' ");
            entity.Property(e => e.Nok).HasDefaultValueSql("0 ");
            entity.Property(e => e.TanggalAkhir).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TanggalAwal).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TanggalSelesai).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TargetSelesai).HasDefaultValueSql("TRUNC(SYSDATE)");
        });

        modelBuilder.Entity<KomitmenYangSelesaiEntity>(entity =>
        {
            entity.Property(e => e.Idk).HasDefaultValueSql("0 ");
            entity.Property(e => e.Idp).HasDefaultValueSql("0 ");
            entity.Property(e => e.Jenis).HasDefaultValueSql("'' ");
            entity.Property(e => e.Kategori).HasDefaultValueSql("'' ");
            entity.Property(e => e.KategoriDetail).HasDefaultValueSql("'' ");
            entity.Property(e => e.Keterangan).HasDefaultValueSql("'' ");
            entity.Property(e => e.Komitmen).HasDefaultValueSql("'' ");
            entity.Property(e => e.Nok).HasDefaultValueSql("0 ");
            entity.Property(e => e.TanggalAkhir).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TanggalAwal).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TanggalSelesai).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TargetSelesai).HasDefaultValueSql("TRUNC(SYSDATE)");
        });

        modelBuilder.Entity<KomitmenYangSelesaiDitindaklanjutiKpwdnEntity>(entity =>
        {
            entity.Property(e => e.Idk).HasDefaultValueSql("0 ");
            entity.Property(e => e.Idp).HasDefaultValueSql("0 ");
            entity.Property(e => e.Jenis).HasDefaultValueSql("'' ");
            entity.Property(e => e.Kategori).HasDefaultValueSql("'' ");
            entity.Property(e => e.KategoriDetail).HasDefaultValueSql("'' ");
            entity.Property(e => e.Keterangan).HasDefaultValueSql("'' ");
            entity.Property(e => e.Komitmen).HasDefaultValueSql("'' ");
            entity.Property(e => e.Nok).HasDefaultValueSql("0 ");
            entity.Property(e => e.TanggalAkhir).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TanggalAwal).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TanggalSelesai).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TargetSelesai).HasDefaultValueSql("TRUNC(SYSDATE)");
        });

        modelBuilder.Entity<KomitmenYangSelesaiLebihCepatEntity>(entity =>
        {
            entity.Property(e => e.Idk).HasDefaultValueSql("0 ");
            entity.Property(e => e.Idp).HasDefaultValueSql("0 ");
            entity.Property(e => e.Jenis).HasDefaultValueSql("'' ");
            entity.Property(e => e.Kategori).HasDefaultValueSql("'' ");
            entity.Property(e => e.KategoriDetail).HasDefaultValueSql("'' ");
            entity.Property(e => e.Keterangan).HasDefaultValueSql("'' ");
            entity.Property(e => e.Komitmen).HasDefaultValueSql("'' ");
            entity.Property(e => e.Nok).HasDefaultValueSql("0 ");
            entity.Property(e => e.TanggalAkhir).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TanggalAwal).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TanggalSelesai).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TargetSelesai).HasDefaultValueSql("TRUNC(SYSDATE)");
        });

        modelBuilder.Entity<PemeriksaanBelumSelesaiEntity>(entity =>
        {
            entity.Property(e => e.Idk).HasDefaultValueSql("0 ");
            entity.Property(e => e.Idp).HasDefaultValueSql("0 ");
            entity.Property(e => e.Jenis).HasDefaultValueSql("'' ");
            entity.Property(e => e.Kategori).HasDefaultValueSql("'' ");
            entity.Property(e => e.KategoriDetail).HasDefaultValueSql("'' ");
            entity.Property(e => e.Keterangan).HasDefaultValueSql("'' ");
            entity.Property(e => e.Komitmen).HasDefaultValueSql("'' ");
            entity.Property(e => e.Nok).HasDefaultValueSql("0 ");
            entity.Property(e => e.TanggalAkhir).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TanggalAwal).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TanggalSelesai).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TargetSelesai).HasDefaultValueSql("TRUNC(SYSDATE)");
        });

        modelBuilder.Entity<PemeriksaanSelesaiKpwdnEntity>(entity =>
        {
            entity.Property(e => e.Idk).HasDefaultValueSql("0 ");
            entity.Property(e => e.Idp).HasDefaultValueSql("0 ");
            entity.Property(e => e.Jenis).HasDefaultValueSql("'' ");
            entity.Property(e => e.Kategori).HasDefaultValueSql("'' ");
            entity.Property(e => e.KategoriDetail).HasDefaultValueSql("'' ");
            entity.Property(e => e.Keterangan).HasDefaultValueSql("'' ");
            entity.Property(e => e.Komitmen).HasDefaultValueSql("'' ");
            entity.Property(e => e.Nok).HasDefaultValueSql("0 ");
            entity.Property(e => e.TanggalAkhir).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TanggalAwal).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TanggalSelesai).HasDefaultValueSql("TRUNC(SYSDATE)");
            entity.Property(e => e.TargetSelesai).HasDefaultValueSql("TRUNC(SYSDATE)");
        });

        modelBuilder.Entity<RekapKomitmenTidakTerkaitIkuOnlineEntity>(entity =>
        {
            entity.Property(e => e.BelumSelesai).HasDefaultValueSql("0 ");
            entity.Property(e => e.Idk).ValueGeneratedOnAdd();
            entity.Property(e => e.Jumlah).HasDefaultValueSql("0 ");
            entity.Property(e => e.NamaBidang).HasDefaultValueSql("'' ");
            entity.Property(e => e.Pencapaian).HasDefaultValueSql("0 ");
            entity.Property(e => e.Selesai).HasDefaultValueSql("0 ");
            entity.Property(e => e.StatusApproval).HasDefaultValueSql("0 ");
            entity.Property(e => e.StatusData).HasDefaultValueSql("1 ");
        });

        modelBuilder.Entity<LogAplikasiEntity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("M_LOG_APLIKASI_PK");

            entity.Property(e => e.Id).HasDefaultValueSql("SYS_GUID() ");
        });

        modelBuilder.Entity<LogPenggunaEntity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("M_LOG_PENGGUNA_PK");

            entity.Property(e => e.Id).HasDefaultValueSql("SYS_GUID() ");
            entity.Property(e => e.IdPengguna).HasDefaultValueSql("SYS_GUID()");
        });

        modelBuilder.Entity<AuditeeEntity>(entity =>
        {
            entity.Property(e => e.Id).HasDefaultValueSql("SYS_GUID() ");
            entity.Property(e => e.StatusAktif).HasDefaultValueSql("1 ");
            entity.Property(e => e.StatusData).HasDefaultValueSql("1");

            entity.HasOne(d => d.IdJenisAuditeeNavigation).WithMany(p => p.MAuditees).HasConstraintName("FK_AUDITEE_JENIS_AUDITEE");
        });

        modelBuilder.Entity<BidangEntity>(entity =>
        {
            entity.Property(e => e.Id).HasDefaultValueSql("SYS_GUID() ");
            entity.Property(e => e.StatusData).HasDefaultValueSql("1");
        });

        modelBuilder.Entity<JenisAuditeeEntity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_M_JENIS_DIVIS");

            entity.Property(e => e.Id).HasDefaultValueSql("SYS_GUID() ");
            entity.Property(e => e.StatusData).HasDefaultValueSql("1");
        });

        modelBuilder.Entity<ObjekPemeriksaanEntity>(entity =>
        {
            entity.Property(e => e.Id).HasDefaultValueSql("SYS_GUID() ");
            entity.Property(e => e.StatusAktif).HasDefaultValueSql("1 ");

            entity.HasOne(d => d.IdBidangNavigation).WithMany(p => p.MObjekPemeriksaans).HasConstraintName("FK_OBJEK_PEMERIKSAAN_BIDANG");
        });

        modelBuilder.HasSequence("AUDITTRAILS_SEQUENCE");
        modelBuilder.HasSequence("M_AUDITTRAILS_SEQUENCE");

        OnModelCreatingPartial(modelBuilder);

        //// views
        //modelBuilder.Entity<UserCustomModel>().HasNoKey();
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
