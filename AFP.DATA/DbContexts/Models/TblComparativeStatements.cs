using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblComparativeStatements
{
    public int IntCsid { get; set; }

    public string? Cscode { get; set; }

    public int? PurchaseRequsitionId { get; set; }

    public string? PurchaseRequsitionCode { get; set; }

    public int? Rfqid { get; set; }

    public string? Rfqcode { get; set; }

    public string? StrVendorCode { get; set; }

    public int? IntBusinessType { get; set; }

    public string? StrVendorName { get; set; }

    public decimal? DecUnitRate { get; set; }

    public decimal? DecTotalPrice { get; set; }

    public decimal? DecAdditionalCost { get; set; }

    public decimal? DecDiscount { get; set; }

    public int? IntPaymentMode { get; set; }

    public int? CreateBy { get; set; }

    public int? UpdateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool? IsActive { get; set; }

    public int? IntVatType { get; set; }

    public decimal? DecVatPercent { get; set; }

    public decimal? DecVatAmount { get; set; }
}
