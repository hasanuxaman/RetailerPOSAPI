using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblSectionLog
{
    public long IntSectionLogId { get; set; }

    public long IntSectionId { get; set; }

    public string StrSectionName { get; set; } = null!;

    public long? IntDepartmentId { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
