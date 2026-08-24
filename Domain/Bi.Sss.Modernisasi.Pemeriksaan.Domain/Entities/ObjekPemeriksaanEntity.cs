
using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;

[Table("M_OBJEK_PEMERIKSAAN")]
public partial class ObjekPemeriksaanEntity : BaseEntity
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }


    [Column("ID_BIDANG")]
    public Guid? IdBidang { get; set; }

    [Column("NAMA_OBJEK_PEMERIKSAAN")]
    [StringLength(150)]
    public string NamaObjekPemeriksaan { get; set; } = null!;

    [Required]
    [Column("STATUS_AKTIF", TypeName = "NUMBER(1)")]
    public bool? StatusAktif { get; set; }

    [ForeignKey("IdBidang")]
    [InverseProperty("MObjekPemeriksaans")]
    public virtual BidangEntity? IdBidangNavigation { get; set; }
}
