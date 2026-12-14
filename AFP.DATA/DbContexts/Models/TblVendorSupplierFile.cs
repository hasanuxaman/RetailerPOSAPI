using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblVendorSupplierFile
{
    public int IntFileId { get; set; }

    public string? StrVendorCode { get; set; }

    public string? StrFilePath { get; set; }

    public string? StrFileName { get; set; }

    public int? CreateBy { get; set; }

    public int? UpdateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool? IsActive { get; set; }
}
