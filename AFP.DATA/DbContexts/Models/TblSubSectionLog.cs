using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblSubSectionLog
{
    public long IntSubSectionLogId { get; set; }

    public long IntSubSectionId { get; set; }

    public string StrSubSectionName { get; set; } = null!;

    public long? IntSectionId { get; set; }

    public long? IntDepartmentId { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
