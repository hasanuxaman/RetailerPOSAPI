using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblPublisherLog
{
    public long IntPublisherLogId { get; set; }

    public long IntPublisherId { get; set; }

    public string StrPublisherName { get; set; } = null!;

    public long? IntCountryId { get; set; }

    public long? IntBookSourceId { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
