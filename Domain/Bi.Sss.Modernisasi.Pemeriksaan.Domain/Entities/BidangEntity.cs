using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;

[Table("M_BIDANG")]
public partial class BidangEntity : BaseEntity
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [Column("KODE_BIDANG")]
    [StringLength(10)]
    public string KodeBidang { get; set; } = null!;

    [Column("NAMA_BIDANG")]
    [StringLength(150)]
    public string NamaBidang { get; set; } = null!;

    [Column("STATUS_AKTIF", TypeName = "NUMBER(1)")]
    public bool? StatusAktif { get; set; }

    [InverseProperty("IdBidangNavigation")]
    public virtual ICollection<ObjekPemeriksaanEntity> MObjekPemeriksaans { get; set; } = new List<ObjekPemeriksaanEntity>();
}
