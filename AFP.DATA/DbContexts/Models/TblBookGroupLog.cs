using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBookGroupLog
{
    public long IntBookGroupLogId { get; set; }

    public long IntBookGroupId { get; set; }

    public string StrBookGroupName { get; set; } = null!;

    public long? IntBusinessUnitId { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
