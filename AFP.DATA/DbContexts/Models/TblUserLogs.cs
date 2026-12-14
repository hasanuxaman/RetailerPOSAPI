using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblUserLogs
{
    public long IntLogId { get; set; }

    public long? IntUserId { get; set; }

    public string? StrMessage { get; set; }

    public string? StrJsonPayload { get; set; }

    public string? StrActionType { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
