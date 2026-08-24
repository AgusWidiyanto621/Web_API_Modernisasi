using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities
{
    [Table("M_LOG_PENGGUNA")]
    public class LogPenggunaEntity
    {
        [Key]
        [Column("ID")]
        public Guid Id { get; set; }

        [Column("ID_PENGGUNA")]
        public Guid? IdPengguna { get; set; }

        [Column("USERNAME")]
        public string? Username { get; set; }

        [Column("EMAIL")]
        public string? Email { get; set; }

        [Column("HOST")]
        public string? Host { get; set; }

        [Column("IP_ADDRESS")]
        public string? IpAddress { get; set; }

        [Column("METHOD")]
        public string? Method { get; set; }

        [Column("CONTROLLER")]
        public string? Controller { get; set; }

        [Column("ACTION")]
        public string? Action { get; set; }

        [Column("OLD_DATA")]
        public string? OldData { get; set; }

        [Column("NEW_DATA")]
        public string? NewData { get; set; }

        [Column("DETAIL_AKTIFITAS")]
        public string? DetailAktifitas { get; set; }

        [Column("REQUEST_ID")]
        public string? RequestId { get; set; }

        [Column("TIMESTAMP")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [Column("STATUS_CODE")]
        public int? StatusCode { get; set; }

        [Column("CREATED_DATE")]
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow;

        [Column("CREATED_BY")]
        public string? CreatedBy { get; set; } = "System";
    }
}
