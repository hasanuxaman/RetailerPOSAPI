using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblRoleHeader
{
    public long IntRoleHeaderId { get; set; }

    public string StrRoleName { get; set; } = null!;

    public string? StrRoleDescription { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
