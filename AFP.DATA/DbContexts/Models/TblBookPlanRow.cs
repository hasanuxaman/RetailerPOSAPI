using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBookPlanRow
{
    public long IntBookPlanRowId { get; set; }

    public long IntBookPlanHeaderId { get; set; }

    public long IntBookPlanTaskId { get; set; }

    public string StrBookCode { get; set; } = null!;

    public long IntAssigneeUserId { get; set; }

    public DateTime DteBookPlanStartTime { get; set; }

    public DateTime DteBookPlanEndTime { get; set; }

    public string? StrCurrentStatus { get; set; }

    public bool? IsDone { get; set; }

    public bool? IsPause { get; set; }

    public bool? IsAccept { get; set; }

    public long? IntBusinessUnitId { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsStatus { get; set; }

    public string? StrComment { get; set; }
}
