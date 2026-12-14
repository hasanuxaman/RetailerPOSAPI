using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBookClassLog
{
    public long IntBookClassLogId { get; set; }

    public long IntBookClassId { get; set; }

    public string StrBookClassName { get; set; } = null!;

    public long? IntBookClassSno { get; set; }

    public long? IntBusinessUnitId { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
