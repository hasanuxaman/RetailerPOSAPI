using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblSubTaskProgressReport
{
    public long IntSubTaskProgressId { get; set; }

    public long IntBookPlanRowSubTaskId { get; set; }

    public long IntBookPlanHeaderId { get; set; }

    public long IntBookPlanTaskId { get; set; }

    public long IntBookPlanSubTaskId { get; set; }

    public string StrBookCode { get; set; } = null!;

    public long IntSubTaskAssigneeUserId { get; set; }

    public DateTime? DteStartTime { get; set; }

    public long IntUpdatedBy { get; set; }

    public long IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
