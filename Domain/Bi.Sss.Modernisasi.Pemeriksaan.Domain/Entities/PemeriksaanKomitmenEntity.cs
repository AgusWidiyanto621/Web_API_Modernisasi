using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Common;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities
{
    [Table("M_PEMERIKSAAN_KOMITMEN")]
    public class PemeriksaanKomitmenEntity : BaseEntity
    {
        [Key]
        [Column("ID")]
        public Guid Id { get; set; }

        [Column("NOMOR_PEMERIKSAAN")]
        public int NomorPemeriksaan { get; set; }

        [Column("BIDANG_ID")]
        public Guid? BidangId { get; set; }

        [Column("IKU_OUTCOME")]
        public bool IkuOutcome { get; set; }

        [Column("JENIS_AUDITEE_ID")]
        public Guid? JenisAuditeeId { get; set; }

        [Column("AUDITEE_ID")]
        public Guid? AuditeeId { get; set; }

        [Column("OBJEK_PEMERIKSAAN_ID")]
        public Guid? ObjekPemeriksaanId { get; set; }

        [Column("POSISI_PEMERIKSAAN")]
        public DateTime? PosisiPemeriksaan { get; set; }

        [Column("DESKRIPSI_PEMERIKSAAN")]
        public string? DeskripsiPemeriksaan { get; set; }

        [Column("DIVISI_ID")]
        public Guid? DivisiId { get; set; }

        [Column("TGL_ENTRY_MEETING")]
        public DateTime? TglEntryMeeting { get; set; }

        [Column("DURASI_PEMERIKSAAN")]
        public int? DurasiPemeriksaan { get; set; }

        [Column("TGL_EXIT_MEETING")]
        public DateTime? TglExitMeeting { get; set; }

        // Belum Selesai | Selesai
        [Column("STATUS")]
        public string? Status { get; set; }

        [Column("DOKUMEN_NAMA")]
        public string? DokumenNama { get; set; }

        // Path fisik file di disk lokal microservice (folder Uploads/pemeriksaan-komitmen/...),
        // diisi lewat endpoint upload-dokumen. DokumenNama tetap dipakai sebagai nama tampilan.
        [Column("DOKUMEN_PATH")]
        public string? DokumenPath { get; set; }

        [Column("TIDAK_MEMILIKI_KOMITMEN")]
        public bool TidakMemilikiKomitmen { get; set; }

        public ICollection<TimPemeriksaEntity> TimPemeriksa { get; set; } = [];

        public ICollection<KomitmenItemEntity> KomitmenItems { get; set; } = [];
    }
}
