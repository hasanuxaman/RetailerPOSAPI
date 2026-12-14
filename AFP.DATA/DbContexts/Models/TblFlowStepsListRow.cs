using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblFlowStepsListRow
{
    public long IntFlowStepsListRowId { get; set; }

    public long? IntFlowHeaderId { get; set; }

    public long? IntFlowStatusId { get; set; }

    public long? IntFlowStatusLevel { get; set; }

    public bool? IsFinalLevel { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsStatus { get; set; }

    public bool? IsActive { get; set; }
}
