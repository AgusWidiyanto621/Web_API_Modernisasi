using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;

[Table("M_JENIS_AUDITEE")]
public partial class JenisAuditeeEntity : BaseEntity
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [Column("KODE_JENIS_AUDITEE")]
    [StringLength(10)]
    public string KodeJenisAuditee { get; set; } = null!;

    [Column("NAMA_JENIS_AUDITEE")]
    [StringLength(150)]
    public string NamaJenisAuditee { get; set; } = null!;


    [InverseProperty("IdJenisAuditeeNavigation")]
    public virtual ICollection<AuditeeEntity> MAuditees { get; set; } = new List<AuditeeEntity>();
}
