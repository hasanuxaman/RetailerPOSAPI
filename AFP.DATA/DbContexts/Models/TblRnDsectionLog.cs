using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblRnDsectionLog
{
    public long IntRnDsectionLogId { get; set; }

    public long IntRnDsectionId { get; set; }

    public string StrRnDsectionName { get; set; } = null!;

    public long? IntBusinessUnitId { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public long? IntSectionId { get; set; }
}
