using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblReportingToLog
{
    public long IntReportingToLogId { get; set; }

    public long IntReportingToId { get; set; }

    public long IntUserId { get; set; }

    public string? StrUserFullName { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
