using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblUserGroupRowLog
{
    public long IntUserGroupRowLogId { get; set; }

    public long IntUserGroupRowId { get; set; }

    public long IntUserGroupHeaderId { get; set; }

    public long IntUserId { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsStatus { get; set; }

    public bool? IsGroupLeader { get; set; }
}
