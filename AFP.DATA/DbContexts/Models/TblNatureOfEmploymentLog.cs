using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblNatureOfEmploymentLog
{
    public long IntNatureOfEmploymentLogId { get; set; }

    public long IntNatureOfEmploymentId { get; set; }

    public string StrNatureOfEmploymentName { get; set; } = null!;

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
