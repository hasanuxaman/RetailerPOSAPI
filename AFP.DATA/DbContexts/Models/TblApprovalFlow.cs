using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblApprovalFlow
{
    public long IntFlowId { get; set; }

    public long IntFunctionId { get; set; }

    public long IntApprovalFlowStepId { get; set; }

    public string StrApprovalFlowStepName { get; set; } = null!;

    public long IntStepNumber { get; set; }

    public long IntApproverId { get; set; }

    public bool IsFinalStep { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime UpdatedAtDate { get; set; }

    public long CreateBy { get; set; }

    public long UpdateBy { get; set; }
}
