using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities
{
    [Table("M_PEMERIKSAAN_TIM")]
    public class TimPemeriksaEntity
    {
        [Key]
        [Column("ID")]
        public Guid Id { get; set; }

        [Column("PEMERIKSAAN_KOMITMEN_ID")]
        public Guid PemeriksaanKomitmenId { get; set; }

        [Column("PEMERIKSA_ID")]
        public Guid? PemeriksaId { get; set; }

        [Column("NIP")]
        public string? Nip { get; set; }

        [Column("NAMA_PEMERIKSA")]
        public string? NamaPemeriksa { get; set; }

        [Column("DEPARTEMEN")]
        public string? Departemen { get; set; }

        // Ketua Tim | Anggota
        [Column("JABATAN")]
        public string? Jabatan { get; set; }

        [ForeignKey(nameof(PemeriksaanKomitmenId))]
        public PemeriksaanKomitmenEntity? PemeriksaanKomitmen { get; set; }
    }
}
