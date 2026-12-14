using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblNotificationsUserGroup
{
    public long IntNotificationsUserGroupId { get; set; }

    public long IntUserId { get; set; }

    public long? IntGroupId { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
