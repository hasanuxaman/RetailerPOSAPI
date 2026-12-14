using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBookPlanSubTask
{
    public long IntBookPlanSubTaskId { get; set; }

    public string StrBookPlanSubTaskName { get; set; } = null!;

    public long? IntBookPlanTaskId { get; set; }

    public long? IntBusinessUnitId { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
