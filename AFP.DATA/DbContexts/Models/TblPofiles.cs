using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblPofiles
{
    public int IntId { get; set; }

    public int? IntPoid { get; set; }

    public string? FileName { get; set; }

    public string? FilePath { get; set; }

    public int? CreateBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool? IsActive { get; set; }
}
