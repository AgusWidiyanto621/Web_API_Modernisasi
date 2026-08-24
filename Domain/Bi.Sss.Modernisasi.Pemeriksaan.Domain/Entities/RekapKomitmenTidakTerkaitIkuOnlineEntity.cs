using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities
{
    [Table("REKAP_KOMITMEN_TIDAK_TERKAIT_IKU_ONLINE")]
    public class RekapKomitmenTidakTerkaitIkuOnlineEntity : BaseEntity
    {
        [Key]
        [Column("IDK")]
        public int Idk { get; set; }

        [Column("ID_BIDANG")]
        public Guid IdBidang { get; set; }

        [Column("NAMA_BIDANG")]
        [StringLength(255)]
        public string NamaBidang { get; set; } = null!;

        [Column("BELUM_SELESAI")]
        public int? BelumSelesai { get; set; }

        [Column("SELESAI")]
        public int? Selesai { get; set; }

        [Column("JUMLAH")]
        public int? Jumlah { get; set; }

        [Column("PENCAPAIAN")]
        public int? Pencapaian { get; set; }
    }
}
