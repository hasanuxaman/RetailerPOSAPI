using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblPaperGsm
{
    public long IntPaperGsmId { get; set; }

    public long IntGsmValue { get; set; }

    public string StrType { get; set; } = null!;

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
