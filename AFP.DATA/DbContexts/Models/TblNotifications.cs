using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblNotifications
{
    public long IntNotificationId { get; set; }

    public string StrMessage { get; set; } = null!;

    public long? IntSentToUserId { get; set; }

    public long? IntSentToGroupId { get; set; }

    public bool IsRead { get; set; }

    public DateTime? DteSentAt { get; set; }

    public DateTime? DteReadAt { get; set; }

    public long IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
