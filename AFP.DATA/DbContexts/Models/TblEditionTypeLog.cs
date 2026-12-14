using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblEditionTypeLog
{
    public long IntEditionTypeLogId { get; set; }

    public long IntEditionTypeId { get; set; }

    public string StrEditionTypeName { get; set; } = null!;

    public long? IntBusinessUnitId { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
