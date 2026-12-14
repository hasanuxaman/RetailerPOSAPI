using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblFlowStep
{
    public long IntFlowStepId { get; set; }

    public string? StrFlowStepName { get; set; }

    public string? StrFlowStepDescription { get; set; }

    public long? IntFlowStepOrder { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime DteCreatedDate { get; set; }

    public bool? IsStatus { get; set; }

    public bool? IsActive { get; set; }
}
