using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bi.Sss.Modernisasi.Moneter.Infrastructure;

[Table("M_KELOMPOK_BANK")]
public partial class MKelompokBank
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [Column("ID_KELOMPOK_BANK_KATEGORI")]
    public Guid? IdKelompokBankKategori { get; set; }

    [Column("ID_KELOMPOK_BANK_PERIODE")]
    public Guid? IdKelompokBankPeriode { get; set; }

    [Column("KODE_KELOMPOK_BANK")]
    [StringLength(50)]
    public string? KodeKelompokBank { get; set; }

    [Column("NAMA_KELOMPOK_BANK")]
    [StringLength(50)]
    public string? NamaKelompokBank { get; set; }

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

    [ForeignKey("IdKelompokBankKategori")]
    [InverseProperty("MKelompokBanks")]
    public virtual MKelompokBankKategori? IdKelompokBankKategoriNavigation { get; set; }

    [ForeignKey("IdKelompokBankPeriode")]
    [InverseProperty("MKelompokBanks")]
    public virtual MKelompokBankPeriode? IdKelompokBankPeriodeNavigation { get; set; }
}
