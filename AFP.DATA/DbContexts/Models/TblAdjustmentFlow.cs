using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblAdjustmentFlow
{
    public long IntAdjustmentFlowId { get; set; }

    public long IntFlowHeaderId { get; set; }

    public long IntCurrentStepId { get; set; }

    public string StrStatus { get; set; } = null!;

    public long IntAdjustmentId { get; set; }

    public string StrAdjustmentType { get; set; } = null!;

    public long IntUpdatedBy { get; set; }

    public long IntCreatedBy { get; set; }

    public DateTime DteUpdatedDate { get; set; }

    public DateTime DteCreatedDate { get; set; }

    public bool IsActive { get; set; }

    public bool IsCancel { get; set; }

    public bool IsComplete { get; set; }

    public string? StrComment { get; set; }
}
