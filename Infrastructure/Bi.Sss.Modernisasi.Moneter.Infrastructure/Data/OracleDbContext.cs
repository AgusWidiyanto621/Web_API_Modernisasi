using System;
using System.Collections.Generic;
using Bi.Sss.Modernisasi.Moneter.Domain.Entities;
using Bi.Sss.Modernisasi.Moneter.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Bi.Sss.Modernisasi.Moneter.Infrastructure.Data;

public partial class OracleDbContext : DbContext
{
    public OracleDbContext(DbContextOptions<OracleDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<MBank> MBanks { get; set; }

    public virtual DbSet<MBankKategori> MBankKategoris { get; set; }

    public virtual DbSet<MKelompokBank> MKelompokBanks { get; set; }

    public virtual DbSet<MKelompokBankKategori> MKelompokBankKategoris { get; set; }

    public virtual DbSet<MKelompokBankPeriode> MKelompokBankPeriodes { get; set; }

    public virtual DbSet<LogPenggunaEntity> LogPenggunas { get; set; }

    public virtual DbSet<LogAplikasiEntity> LogA { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema("BISSSG2")
            .UseCollation("USING_NLS_COMP");

        modelBuilder.Entity<MBank>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("SYS_C0035560");

            entity.Property(e => e.Id).HasDefaultValueSql("SYS_GUID() ");
        });

        modelBuilder.Entity<MBankKategori>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<MKelompokBank>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("M_KELOMPOK_BANK_PK");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("SYS_GUID()");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("SYSTIMESTAMP");

            entity.Property(e => e.StatusApproval)
                .HasDefaultValueSql("0");

            entity.Property(e => e.StatusData)
                .HasDefaultValueSql("1");

            entity.HasOne(d => d.IdKelompokBankKategoriNavigation)
                .WithMany(p => p.MKelompokBanks)
                .HasConstraintName("M_KELOMPOK_BANK_M_KELOMPOK_BANK_KATEGORI_FK");

            entity.HasOne(d => d.IdKelompokBankPeriodeNavigation)
                .WithMany(p => p.MKelompokBanks)
                .HasConstraintName("M_KELOMPOK_BANK_M_KELOMPOK_BANK_PERIODE_FK");
        });

        modelBuilder.Entity<MKelompokBankKategori>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("M_KELOMPOK_BANK_KATEGORI_PK");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("SYS_GUID()");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("SYSTIMESTAMP");

            entity.Property(e => e.StatusApproval)
                .HasDefaultValueSql("0");

            entity.Property(e => e.StatusData)
                .HasDefaultValueSql("1");
        });

        modelBuilder.Entity<MKelompokBankPeriode>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("M_KELOMPOK_BANK_PERIODE_PK");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("SYS_GUID()");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("SYSTIMESTAMP");

            entity.Property(e => e.StatusApproval)
                .HasDefaultValueSql("0");

            entity.Property(e => e.StatusData)
                .HasDefaultValueSql("1");

            entity.Property(e => e.TanggalAwal)
                .HasDefaultValueSql("SYSTIMESTAMP");

            entity.Property(e => e.TanggalAkhir)
                .HasDefaultValueSql("SYSTIMESTAMP");
        });

        modelBuilder.Entity<LogPenggunaEntity>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("M_LOG_PENGGUNA_PK");

            entity.Property(e => e.Id)
                .HasColumnName("ID")
                .HasDefaultValueSql("SYS_GUID()");

            entity.Property(e => e.IdPengguna)
                .HasColumnName("ID_PENGGUNA");

            entity.Property(e => e.Username)
                .HasColumnName("USERNAME");

            entity.Property(e => e.Email)
                .HasColumnName("EMAIL");

            entity.Property(e => e.Host)
                .HasColumnName("HOST");

            entity.Property(e => e.IpAddress)
                .HasColumnName("IP_ADDRESS");

            entity.Property(e => e.Method)
                .HasColumnName("METHOD");

            entity.Property(e => e.Controller)
                .HasColumnName("CONTROLLER");

            entity.Property(e => e.Action)
                .HasColumnName("ACTION");

            entity.Property(e => e.OldData)
                .HasColumnName("OLD_DATA");

            entity.Property(e => e.NewData)
                .HasColumnName("NEW_DATA");

            entity.Property(e => e.DetailAktifitas)
                .HasColumnName("DETAIL_AKTIFITAS");

            entity.Property(e => e.RequestId)
                .HasColumnName("REQUEST_ID");

            entity.Property(e => e.Timestamp)
                .HasColumnName("TIMESTAMP")
                .HasDefaultValueSql("SYSTIMESTAMP");

            entity.Property(e => e.StatusCode)
                .HasColumnName("STATUS_CODE");

            entity.Property(e => e.CreatedDate)
                .HasColumnName("CREATED_DATE")
                .HasDefaultValueSql("SYSTIMESTAMP");

            entity.Property(e => e.CreatedBy)
                .HasColumnName("CREATED_BY")
                .HasDefaultValue("System");

            entity.ToTable("M_LOG_PENGGUNA");
        });

        modelBuilder.Entity<LogAplikasiEntity>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("M_LOG_APLIKASI_PK");

            entity.Property(e => e.Id)
                .HasColumnName("ID")
                .HasDefaultValueSql("SYS_GUID()");

            entity.Property(e => e.IpAddress)
                .HasColumnName("IP_ADDRESS");

            entity.Property(e => e.RequestId)
                .HasColumnName("REQUEST_ID");

            entity.Property(e => e.RequestMessage)
                .HasColumnName("REQUEST_MESSAGE");

            entity.Property(e => e.ResponseMessage)
                .HasColumnName("RESPONSE_MESSAGE");

            entity.Property(e => e.Method)
                .HasColumnName("METHOD");

            entity.Property(e => e.Path)
                .HasColumnName("PATH");

            entity.Property(e => e.StatusCode)
                .HasColumnName("STATUS_CODE");

            entity.Property(e => e.CreatedDate)
                .HasColumnName("CREATED_DATE")
                .HasDefaultValueSql("SYSTIMESTAMP");

            entity.Property(e => e.CreatedBy)
                .HasColumnName("CREATED_BY")
                .HasDefaultValue("System");

            entity.ToTable("M_LOG_APLIKASI");
        });

        modelBuilder.HasSequence("AUDITTRAILS_SEQUENCE");
        modelBuilder.HasSequence("M_AUDITTRAILS_SEQUENCE");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
