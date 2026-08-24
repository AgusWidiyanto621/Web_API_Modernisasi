using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bi.Sss.Modernisasi.Moneter.Infrastructure;

[Table("M_KELOMPOK_BANK_KATEGORI")]
public partial class MKelompokBankKategori
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [Column("KELOMPOK_BANK_KATEGORI")]
    [StringLength(50)]
    public string? KelompokBankKategori { get; set; }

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

    [InverseProperty("IdKelompokBankKategoriNavigation")]
    public virtual ICollection<MKelompokBank> MKelompokBanks { get; set; } = new List<MKelompokBank>();
}
