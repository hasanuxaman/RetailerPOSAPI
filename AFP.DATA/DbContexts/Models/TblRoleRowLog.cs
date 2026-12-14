using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblRoleRowLog
{
    public long IntRoleRowLogId { get; set; }

    public long IntRoleRowId { get; set; }

    public long IntRoleHeaderId { get; set; }

    public long IntNavigationItemId { get; set; }

    public bool? IsCreate { get; set; }

    public bool? IsRead { get; set; }

    public bool? IsUpdate { get; set; }

    public bool? IsDelete { get; set; }

    public bool? IsStatus { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
