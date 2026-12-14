using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBookModeLog
{
    public long IntBookModeLogId { get; set; }

    public long IntBookModeId { get; set; }

    public string StrBookModeName { get; set; } = null!;

    public long? IntBusinessUnitId { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
