using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblComparativeStatementFiles
{
    public int IntId { get; set; }

    public int? IntComparativeStatementId { get; set; }

    public string? FileName { get; set; }

    public DateTime? LastModified { get; set; }

    public long? FileSize { get; set; }

    public string? FileType { get; set; }

    public int? CreateBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool? IsActive { get; set; }

    public string? FilePath { get; set; }
}
