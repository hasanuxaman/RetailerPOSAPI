using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBookPlanTaskLog
{
    public long IntBookPlanTaskLogId { get; set; }

    public long IntBookPlanTaskId { get; set; }

    public string StrBookPlanTaskName { get; set; } = null!;

    public long? IntBusinessUnitId { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
