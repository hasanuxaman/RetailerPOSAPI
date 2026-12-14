using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblVendorSupItemMaster
{
    public int IntVendorItemMasterId { get; set; }

    public string? StrVendorSuplierCode { get; set; }

    public int? ItemMasterId { get; set; }

    public string? StrVendorItemMasterName { get; set; }

    public int? CreateBy { get; set; }

    public int? UpdateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool? IsActive { get; set; }
}
