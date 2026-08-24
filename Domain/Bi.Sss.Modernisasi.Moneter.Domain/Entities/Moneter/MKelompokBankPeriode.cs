using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bi.Sss.Modernisasi.Moneter.Infrastructure;

[Table("M_KELOMPOK_BANK_PERIODE")]
public partial class MKelompokBankPeriode
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [Column("KELOMPOK_BANK_PERIODE")]
    [StringLength(50)]
    public string? KelompokBankPeriode { get; set; }

    [Column("TANGGAL_AWAL")]
    public DateTimeOffset? TanggalAwal { get; set; }

    [Column("TANGGAL_AKHIR")]
    public DateTimeOffset? TanggalAkhir { get; set; }

    [Required]
    [Column("STATUS_DATA", TypeName = "NUMBER(1)")]
    public bool? StatusData { get; set; }

    [Required]
    [Column("STATUS_APPROVAL", TypeName = "NUMBER(1)")]
    public bool? StatusApproval { get; set; }

    [Column("CREATED_BY")]
    [StringLength(50)]
    public string? CreatedBy { get; set; }

    [Column("CREATED_DATE")]
    public DateTimeOffset CreatedDate { get; set; }

    [Column("MODIFIED_BY")]
    [StringLength(50)]
    public string? ModifiedBy { get; set; }

    [Column("MODIFIED_DATE")]
    public DateTimeOffset? ModifiedDate { get; set; }

    [Column("APPROVED_BY")]
    [StringLength(50)]
    public string? ApprovedBy { get; set; }

    [Column("APPROVED_DATE")]
    public DateTimeOffset? ApprovedDate { get; set; }

    [InverseProperty("IdKelompokBankPeriodeNavigation")]
    public virtual ICollection<MKelompokBank> MKelompokBanks { get; set; } = new List<MKelompokBank>();
}
