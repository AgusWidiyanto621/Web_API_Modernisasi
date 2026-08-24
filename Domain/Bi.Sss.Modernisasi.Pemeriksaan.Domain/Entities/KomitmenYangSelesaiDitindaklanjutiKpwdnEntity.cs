using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities
{
    // Tabel legacy Oracle (bukan dibuat lewat EF migration di sini) — primary key-nya IDK
    // (number, di-generate manual oleh aplikasi, bukan sequence/identity DB).
    [Table("KOMITMEN_YANG_SELESAI_DITINDAKLANJUTI_KPWDN")]
    public class KomitmenYangSelesaiDitindaklanjutiKpwdnEntity
    {
        [Key]
        [Column("IDK")]
        public int Idk { get; set; }

        [Column("IDP")]
        public int Idp { get; set; }

        [Column("NOK")]
        public int Nok { get; set; }

        [Column("POSISI_PEM")]
        public DateTime? PosisiPem { get; set; }

        [Column("KATEGORI_DETAIL")]
        public string KategoriDetail { get; set; } = string.Empty;

        [Column("KOMITMEN")]
        public string Komitmen { get; set; } = string.Empty;

        [Column("TARGET_SELESAI")]
        public DateTime? TargetSelesai { get; set; }

        [Column("TANGGAL_SELESAI")]
        public DateTime? TanggalSelesai { get; set; }

        [Column("TANGGAL_AWAL")]
        public DateTime? TanggalAwal { get; set; }

        [Column("TANGGAL_AKHIR")]
        public DateTime? TanggalAkhir { get; set; }

        [Column("JENIS")]
        public string Jenis { get; set; } = string.Empty;

        [Column("KATEGORI")]
        public string Kategori { get; set; } = string.Empty;

        [Column("KETERANGAN")]
        public string Keterangan { get; set; } = string.Empty;

        [Column("STATUS_DATA")]
        public int StatusData { get; set; }

        [Column("STATUS_APPROVAL")]
        public int StatusApproval { get; set; }

        [Column("CREATED_DATE")]
        public DateTime? CreatedDate { get; set; }

        [Column("CREATED_BY")]
        public string? CreatedBy { get; set; }

        [Column("MODIFIED_DATE")]
        public DateTime? ModifiedDate { get; set; }

        [Column("MODIFIED_BY")]
        public string? ModifiedBy { get; set; }

        [Column("APPROVED_DATE")]
        public DateTime? ApprovedDate { get; set; }

        [Column("APPROVED_BY")]
        public string? ApprovedBy { get; set; }
    }
}
