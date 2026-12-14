using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBookBindingTypeLog
{
    public long IntBookBindingTypeLogId { get; set; }

    public long IntBookBindingTypeId { get; set; }

    public string StrBookBindingTypeName { get; set; } = null!;

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
