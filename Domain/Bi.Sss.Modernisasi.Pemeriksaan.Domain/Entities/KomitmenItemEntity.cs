using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities
{
    [Table("M_PEMERIKSAAN_KOMITMEN_ITEM")]
    public class KomitmenItemEntity
    {
        [Key]
        [Column("ID")]
        public Guid Id { get; set; }

        [Column("PEMERIKSAAN_KOMITMEN_ID")]
        public Guid PemeriksaanKomitmenId { get; set; }

        [Column("NAMA_KOMITMEN")]
        public string? NamaKomitmen { get; set; }

        [Column("TARGET_SELESAI")]
        public DateTime? TargetSelesai { get; set; }

        // Belum Selesai | Selesai
        [Column("STATUS")]
        public string? Status { get; set; }

        [Column("TANGGAL_SELESAI")]
        public DateTime? TanggalSelesai { get; set; }

        [Column("KETERANGAN")]
        public string? Keterangan { get; set; }

        [ForeignKey(nameof(PemeriksaanKomitmenId))]
        public PemeriksaanKomitmenEntity? PemeriksaanKomitmen { get; set; }
    }
}
