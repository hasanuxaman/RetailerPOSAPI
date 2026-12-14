using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblAdjustmentValue
{
    public long IntAdjustmentValueId { get; set; }

    public long IntAdjustmentFlowId { get; set; }

    public string StrAdjustmentKey { get; set; } = null!;

    public string StrAdjustmentValue { get; set; } = null!;

    public long IntUpdatedBy { get; set; }

    public long IntCreatedBy { get; set; }

    public DateTime DteUpdatedDate { get; set; }

    public DateTime DteCreatedDate { get; set; }

    public bool IsActive { get; set; }
}
