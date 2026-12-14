using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBookPlanRowSubTask
{
    public long IntBookPlanRowSubTaskId { get; set; }

    public long IntBookPlanHeaderId { get; set; }

    public long IntBookPlanTaskId { get; set; }

    public long IntBookPlanSubTaskId { get; set; }

    public string StrBookCode { get; set; } = null!;

    public long IntSubTaskAssigneeUserId { get; set; }

    public decimal? NumAssignAmount { get; set; }

    public long? IntBookPlanUnitId { get; set; }

    public DateTime DteSubTaskStartTime { get; set; }

    public DateTime DteSubTaskEndTime { get; set; }

    public string StrCurrentStatus { get; set; } = null!;

    public bool? IsDone { get; set; }

    public bool? IsPause { get; set; }

    public bool? IsAccept { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsStatus { get; set; }

    public long? IntBookPlanRowId { get; set; }

    public decimal? NumReceivedAmount { get; set; }

    public bool? IsInprogress { get; set; }

    public string? StrComment { get; set; }
}
