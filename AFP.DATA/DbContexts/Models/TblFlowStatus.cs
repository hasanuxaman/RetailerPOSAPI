using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblFlowStatus
{
    public long IntFlowStatusId { get; set; }

    public string? StrFlowStatusName { get; set; }

    public string? StrFlowStatusCode { get; set; }

    public long? IntFlowStepOrder { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsStatus { get; set; }

    public bool? IsActive { get; set; }
}
