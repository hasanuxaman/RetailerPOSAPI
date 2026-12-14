using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblWorkOrderSubTaskLog
{
    public long IntWorkOrderSubTaskLogId { get; set; }

    public long IntWorkOrderSubTaskId { get; set; }

    public string? StrWorkOrderNo { get; set; }

    public long? IntBookPlanHeaderId { get; set; }

    public long? IntBookPlanRowId { get; set; }

    public long? IntBookPlanTaskId { get; set; }

    public long? IntBookPlanSubTaskId { get; set; }

    public string? StrBookCode { get; set; }

    public long? IntSubTaskAssigneeUserId { get; set; }

    public decimal? NumAssignAmount { get; set; }

    public decimal? NumReceivedAmount { get; set; }

    public long? IntBookPlanUnitId { get; set; }

    public string? StrCurrentStatus { get; set; }

    public string? StrActionType { get; set; }

    public string? StrPauseReason { get; set; }

    public bool? IsDone { get; set; }

    public bool? IsPause { get; set; }

    public bool? IsAccept { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsStatus { get; set; }

    public bool? IsBillGenerate { get; set; }
}
