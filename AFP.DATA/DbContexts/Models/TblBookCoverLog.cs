using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBookCoverLog
{
    public long IntBookCoverLogId { get; set; }

    public long IntBookCoverId { get; set; }

    public string StrBookCoverName { get; set; } = null!;

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public string? StrType { get; set; }

    public long? IntUomconvertion { get; set; }
}
