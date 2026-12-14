using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblVendSupplItemGroup
{
    public int IntVendorItemGroupId { get; set; }

    public string? StrVendorSuplierCode { get; set; }

    public int? IntItemGroupId { get; set; }

    public string? StrVendorItemGroupName { get; set; }

    public int? CreateBy { get; set; }

    public int? UpdateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool? IsActive { get; set; }
}
