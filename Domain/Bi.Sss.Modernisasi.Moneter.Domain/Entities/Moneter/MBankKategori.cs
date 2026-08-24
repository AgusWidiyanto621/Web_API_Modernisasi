using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Bi.Sss.Modernisasi.Moneter.Infrastructure;

[Table("M_BANK_KATEGORI")]
public partial class MBankKategori
{
    [Key]
    [Column("ID")]
    public Guid Id { get; set; }

    [Column("NAMA_KATEGORI")]
    [StringLength(100)]
    public string NamaKategori { get; set; } = null!;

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
}
