using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblMatterArchiveLog
{
    public long IntMatterArchiveLogId { get; set; }

    public long IntMatterArchiveId { get; set; }

    public string StrBookCode { get; set; } = null!;

    public string StrUploadedFilePath { get; set; } = null!;

    public string StrOriginalFileName { get; set; } = null!;

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
