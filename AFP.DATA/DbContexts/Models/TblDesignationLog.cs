using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblDesignationLog
{
    public long IntDesignationLogId { get; set; }

    public long IntDesignationId { get; set; }

    public string StrDesignationName { get; set; } = null!;

    public long? IntUpdatedBy { get; set; }

    public long IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
