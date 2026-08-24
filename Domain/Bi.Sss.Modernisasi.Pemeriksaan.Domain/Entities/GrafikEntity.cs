using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities
{
    [Table("GRAFIK")]
    public partial class GrafikEntity : BaseEntity
    {
        [Key]
        [Column("ID_IKU")]
        public int IdIku { get; set; } 

        [Column("NAMA_IKU")]
        [StringLength(255)]
        public string NamaIku { get; set; } = string.Empty;

        [Column("ID_DIVISI")]
        public Guid IdDivisi { get; set; } = Guid.Empty;

        [Column("NAMA_DIVISI")]
        [StringLength(255)]
        public string NamaDivisi { get; set; } = string.Empty;

        [Column("BULAN")]
        [StringLength(50)]
        public string Bulan { get; set; } = string.Empty;

        [Column("BELUM_SELESAI")]
        public int BelumSelesai { get; set; }

        [Column("SELESAI")]
        public int Selesai { get; set; }
    }
}
