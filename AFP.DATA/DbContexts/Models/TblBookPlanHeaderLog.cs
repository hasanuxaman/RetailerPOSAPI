using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBookPlanHeaderLog
{
    public long IntBookPlanHeaderLogId { get; set; }

    public long IntBookPlanHeaderId { get; set; }

    public string StrBookCode { get; set; } = null!;

    public string StrPlanId { get; set; } = null!;

    public string? StrPlannedForma { get; set; }

    public long? IntBookSizeId { get; set; }

    public string? StrPlannedPage { get; set; }

    public long? IntPaperSizeId { get; set; }

    public string StrCurrentStatus { get; set; } = null!;

    public bool? IsDone { get; set; }

    public bool? IsPause { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public long? IntBusinessUnitId { get; set; }

    public string? StrComment { get; set; }
}
