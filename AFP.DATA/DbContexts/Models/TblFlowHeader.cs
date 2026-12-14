using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblFlowHeader
{
    public long IntFlowHeaderId { get; set; }

    public string? StrFlowName { get; set; }

    public string? StrFlowCode { get; set; }

    public string? StrFlowDescription { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsStatus { get; set; }

    public bool? IsActive { get; set; }
}
