using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Domain.Common
{
    public abstract class BaseEntity
    {
        [Column("STATUS_DATA")]
        public int StatusData { get; set; } = 1;

        [Column("STATUS_APPROVAL")]
        public int StatusApproval { get; set; } = 0;

        [Column("CREATED_DATE")]
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow;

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
