using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Bi.Sss.Modernisasi.Moneter.Domain.Entities
{
    [Table("MON_KWBJ_JANGKA_PENDEK")]
    public class KewajibanJangkaPendekEntity
    {
        [Key]
        [Column("ID")]
        public Guid Id { get; set; } = Guid.NewGuid();


        [Column("KELOMPOK_BANK")]
        public string? KelompokBank { get; set; }

        [Column("SANDI_BANK")]
        public string? SandiBank { get; set; }

        [Column("BANK")]
        public string? Bank { get; set; }

        [Column("TGL_GIRO")]
        public string? TGL_Giro { get; set; }

        [Column("CREATED_BY")]
        public string? CreatedBy { get; set; }

        [Column("CREATED_DATE")]
        public DateTime? CreatedDate { get; set; }

        [Column("MODIFIED_BY")]
        public string? ModifiedBy { get; set; }

        [Column("MODIFIED_DATE")]
        public DateTime? ModifiedDate { get; set; }
    }
}
