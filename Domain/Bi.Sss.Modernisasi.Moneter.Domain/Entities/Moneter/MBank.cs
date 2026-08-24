using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bi.Sss.Modernisasi.Moneter.Infrastructure;

[Table("M_BANK")]
public partial class MBank
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [Column("SANDI_BANK")]
    [StringLength(10)]
    public string? SandiBank { get; set; }

    [Column("BANK")]
    [StringLength(255)]
    public string? Bank { get; set; }

    [Column("BID")]
    [StringLength(20)]
    public string? Bid { get; set; }

    [Column("ID_BANK_KATEGORI")]
    public Guid? IdBankKategori { get; set; }

    [Column("CREATED_BY")]
    [StringLength(100)]
    public string? CreatedBy { get; set; }

    [Column("CREATED_AT", TypeName = "DATE")]
    public DateTime? CreatedAt { get; set; }

    [Column("MODIFIED_BY")]
    [StringLength(100)]
    public string? ModifiedBy { get; set; }

    [Column("MODIFIED_AT", TypeName = "DATE")]
    public DateTime? ModifiedAt { get; set; }

    [Column("BB30", TypeName = "NUMBER(1)")]
    public bool? Bb30 { get; set; }

    [Column("PD", TypeName = "NUMBER(1)")]
    public bool? Pd { get; set; }

    [Column("BB35", TypeName = "NUMBER(1)")]
    public bool? Bb35 { get; set; }
}
