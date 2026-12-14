using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblFlowUserStepsRow
{
    public long IntFlowUserStepsRowId { get; set; }

    public long? IntAssignId { get; set; }

    public string? StrAssignType { get; set; }

    public long? IntFlowHeaderId { get; set; }

    public long? IntFlowStepsListRowId { get; set; }

    public bool? IsFinalLevel { get; set; }

    public bool? IsApprove { get; set; }

    public bool? IsReject { get; set; }

    public bool? IsCancel { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsStatus { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsUpdate { get; set; }
}
