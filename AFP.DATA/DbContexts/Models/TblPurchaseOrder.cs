using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblPurchaseOrder
{
    public int IntId { get; set; }

    public int? RequsitionId { get; set; }

    public int? Csid { get; set; }

    public string? Cscode { get; set; }

    public string? Pocode { get; set; }

    public string? StrVendorCode { get; set; }

    public int? IntBusinessType { get; set; }

    public string? StrVendorName { get; set; }

    public decimal? DecUnitRate { get; set; }

    public decimal? DecTotalPrice { get; set; }

    public decimal? DecAdditionalCost { get; set; }

    public decimal? DecDiscount { get; set; }

    public decimal? DecVat { get; set; }

    public decimal? DecVatAmount { get; set; }

    public decimal? DecNetPrice { get; set; }

    public int? IntPaymentMode { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public string? StrNote { get; set; }

    public int? CreateBy { get; set; }

    public int? UpdateBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }
}
