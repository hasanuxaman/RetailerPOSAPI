using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblJobExecutionLog
{
    public long IntLogId { get; set; }

    public string? StrJobName { get; set; }

    public DateTime? DteExecutionTime { get; set; }

    public string? StrStatus { get; set; }

    public string? StrErrorMessage { get; set; }
}
