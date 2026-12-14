using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblVendSuppProduct
{
    public int IntVendorProductId { get; set; }

    public string? StrVendorSuplierCode { get; set; }

    public int? IntProductId { get; set; }

    public string? StrVendorProductName { get; set; }

    public int? CreateBy { get; set; }

    public int? UpdateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool? IsActive { get; set; }
}
