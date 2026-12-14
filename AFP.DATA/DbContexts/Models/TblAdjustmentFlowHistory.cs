using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblAdjustmentFlowHistory
{
    public long IntAdjustmentFlowHistoryId { get; set; }

    public long IntAdjustmentFlowId { get; set; }

    public long IntFlowStepId { get; set; }

    public string StrAction { get; set; } = null!;

    public string? StrNextAction { get; set; }

    public string? StrActionType { get; set; }

    public string? StrComment { get; set; }

    public long IntUpdatedBy { get; set; }

    public long IntCreatedBy { get; set; }

    public DateTime DteUpdatedDate { get; set; }

    public DateTime DteCreatedDate { get; set; }

    public bool IsActive { get; set; }

    public bool IsCancel { get; set; }
}
