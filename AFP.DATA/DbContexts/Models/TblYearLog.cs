using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblYearLog
{
    public long IntYearLogId { get; set; }

    public long IntYearId { get; set; }

    public string StrYearNameEnglish { get; set; } = null!;

    public string? StrYearNameBangla { get; set; }

    public long? IntBusinessUnitId { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
