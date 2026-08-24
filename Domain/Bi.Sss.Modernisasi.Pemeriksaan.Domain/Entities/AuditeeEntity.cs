using Bi.Sss.Modernisasi.Pemeriksaan.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Domain.Entities;

[Table("M_AUDITEE")]
public partial class AuditeeEntity : BaseEntity
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [Column("NAMA_AUDITEE")]
    [StringLength(200)]
    public string NamaAuditee { get; set; } = null!;

    [Column("SINGKATAN_AUDITEE")]
    [StringLength(100)]
    public string? SingkatanAuditee { get; set; }

    [Required]
    [Column("STATUS_AKTIF", TypeName = "NUMBER(1)")]
    public bool? StatusAktif { get; set; }

    [Column("KODE_AUDITEE")]
    [StringLength(100)]
    public string? KodeAuditee { get; set; }

    [Column("ID_JENIS_AUDITEE")]
    public Guid? IdJenisAuditee { get; set; }

    [Column("KOMBINASI_1")]
    [StringLength(300)]
    public string? Kombinasi1 { get; set; }

    [Column("KOMBINASI_2")]
    [StringLength(300)]
    public string? Kombinasi2 { get; set; }

    [ForeignKey("IdJenisAuditee")]
    [InverseProperty("MAuditees")]
    public virtual JenisAuditeeEntity? IdJenisAuditeeNavigation { get; set; }
}
