using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblDeviceLock
{
    public long IntDeviceLockId { get; set; }

    public string StrDeviceId { get; set; } = null!;

    public bool? IsLocked { get; set; }

    public DateTime? DteLockTime { get; set; }

    public DateTime? DteUnlockTime { get; set; }

    public long? IntUserId { get; set; }
}
