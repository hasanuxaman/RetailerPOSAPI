using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblNavigationItemLog
{
    public long IntNavigationLogId { get; set; }

    public long IntItemId { get; set; }

    public string? StrTitle { get; set; }

    public string? StrType { get; set; }

    public string? StrIcon { get; set; }

    public string? StrUrl { get; set; }

    public string? StrBaseUrl { get; set; }

    public long? IntParentId { get; set; }

    public long IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public long? IntLabelSl { get; set; }
}
