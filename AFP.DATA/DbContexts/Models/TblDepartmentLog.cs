using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblDepartmentLog
{
    public long IntDepartmentLogId { get; set; }

    public long IntDepartmentId { get; set; }

    public string StrDepartmentName { get; set; } = null!;

    public long? IntUpdatedBy { get; set; }

    public long IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
