using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities
{
    [Table("M_LOG_APLIKASI")]
    public class LogAplikasiEntity
    {
        [Key]
        [Column("ID")]
        public Guid Id { get; set; }

        [Column("IP_ADDRESS")]
        public string? IpAddress { get; set; }

        [Column("REQUEST_ID")]
        public string? RequestId { get; set; }

        [Column("REQUEST_MESSAGE")]
        public string? RequestMessage { get; set; }

        [Column("RESPONSE_MESSAGE")]
        public string? ResponseMessage { get; set; }

        [Column("METHOD")]
        public string? Method { get; set; }

        [Column("PATH")]
        public string? Path { get; set; }

        [Column("STATUS_CODE")]
        public int? StatusCode { get; set; }

        [Column("CREATED_DATE")]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [Column("CREATED_BY")]
        public string? CreatedBy { get; set; } = "System";
    }
}
