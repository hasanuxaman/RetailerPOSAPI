using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblCsflowInstanceHistory
{
    public long IntFlowInstanceHistoryId { get; set; }

    public long IntFlowInstanceId { get; set; }

    public string StrCscode { get; set; } = null!;

    public long IntFlowStepId { get; set; }

    public string StrAction { get; set; } = null!;

    public string? StrActionType { get; set; }

    public string? StrComments { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long IntCreatedBy { get; set; }

    public DateTime DteUpdatedDate { get; set; }

    public DateTime DteCreatedDate { get; set; }

    public bool? IsCancel { get; set; }

    public bool IsActive { get; set; }

    public string? StrNextAction { get; set; }

    public string? StrVendorCode { get; set; }

    public string? StrVendorName { get; set; }

    public bool? StrVendorRecomanded { get; set; }

    public bool? IsFinalVendor { get; set; }
}
