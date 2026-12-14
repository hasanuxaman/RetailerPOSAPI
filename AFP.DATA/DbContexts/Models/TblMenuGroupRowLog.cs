using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblMenuGroupRowLog
{
    public long InMenuGroupRowLogId { get; set; }

    public long InMenuGroupRowId { get; set; }

    public long IntUserGroupHeaderId { get; set; }

    public long IntNavigationItemId { get; set; }

    public bool? IsCreate { get; set; }

    public bool? IsRead { get; set; }

    public bool? IsUpdate { get; set; }

    public bool? IsDelete { get; set; }

    public bool? IsStatus { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
