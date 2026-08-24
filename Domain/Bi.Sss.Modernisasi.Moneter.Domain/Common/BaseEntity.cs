using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bi.Sss.Modernisasi.Moneter.Domain.Common
{
    public abstract class BaseEntity
    {
        [Key]
        [Column("ID")]
        public Guid Id { get; set; }

        [Column("CREATED_BY")]
        public string? CreatedBy { get; set; }

        [Column("CREATED_AT")]
        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("MODIFIED_BY")]
        public string? ModifiedBy { get; set; }

        [Column("MODIFIED_AT")]
        public DateTime? ModifiedAt { get; set; }
    }
}
