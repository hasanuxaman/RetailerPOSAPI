using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBookOptionLog
{
    public long IntBookOptionLogId { get; set; }

    public long IntBookOptionId { get; set; }

    public string StrEditionTypeName { get; set; } = null!;

    public long? IntBusinessUnitId { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
