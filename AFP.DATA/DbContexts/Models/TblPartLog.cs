using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblPartLog
{
    public long IntPartLogId { get; set; }

    public long IntPartId { get; set; }

    public string StrPartName { get; set; } = null!;

    public long? IntBusinessUnitId { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public string? StrPartCode { get; set; }
}
