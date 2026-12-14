using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBusinessUnitLog
{
    public long IntBusinessUnitLogId { get; set; }

    public long IntBusinessUnitId { get; set; }

    public string StrCompanyName { get; set; } = null!;

    public long IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public long? IntSbutypeId { get; set; }
}
