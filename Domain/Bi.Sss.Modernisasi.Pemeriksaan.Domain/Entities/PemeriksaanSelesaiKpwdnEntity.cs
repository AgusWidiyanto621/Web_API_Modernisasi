using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities
{
    [Table("PEMERIKSAAN_SELESAI_KPWDN")]
    public partial class PemeriksaanSelesaiKpwdnEntity : BaseEntity
    {
        [Key]
        [Column("IDK")]
        public int Idk { get; set; }

        [Column("IDP")]
        public int Idp { get; set; }

        [Column("NOK")]
        public int Nok { get; set; }

        [Column("POSISI_PEM", TypeName = "DATE")]
        public DateTime? PosisiPem { get; set; }

        [Column("KATEGORI_DETAIL")]
        [StringLength(255)]
        public string KategoriDetail { get; set; } = null!;

        [Column("KOMITMEN")]
        [StringLength(255)]
        public string Komitmen { get; set; } = null!;

        [Column("TARGET_SELESAI", TypeName = "DATE")]
        public DateTime? TargetSelesai { get; set; }

        [Column("TANGGAL_SELESAI", TypeName = "DATE")]
        public DateTime? TanggalSelesai { get; set; }

        [Column("TANGGAL_AWAL", TypeName = "DATE")]
        public DateTime? TanggalAwal { get; set; }

        [Column("TANGGAL_AKHIR", TypeName = "DATE")]
        public DateTime? TanggalAkhir { get; set; }

        [Column("JENIS")]
        [StringLength(100)]
        public string Jenis { get; set; } = null!;

        [Column("KATEGORI")]
        [StringLength(100)]
        public string Kategori { get; set; } = null!;

        [Column("KETERANGAN")]
        [StringLength(1000)]
        public string Keterangan { get; set; } = null!;
    }
}
