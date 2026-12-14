using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblUserGroupHeaderLog
{
    public long IntUserGroupHeaderLogId { get; set; }

    public long IntUserGroupHeaderId { get; set; }

    public string StrUserGroupName { get; set; } = null!;

    public bool? IsStatus { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public string? StrGroupDescription { get; set; }

    public string? StrGroupCode { get; set; }

    public string? StrGroupType { get; set; }
}
