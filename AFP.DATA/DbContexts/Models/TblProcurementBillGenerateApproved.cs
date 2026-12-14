using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblProcurementBillGenerateApproved
{
    public int IntBillId { get; set; }

    public string? StrBillCode { get; set; }

    public string? StrPrcode { get; set; }

    public string? StrVendorCode { get; set; }

    public string? StrVendorName { get; set; }

    public int? IntRequisitionTypeOrFor { get; set; }

    public int? IntProductId { get; set; }

    public int? IntStoreId { get; set; }

    public string? StrGrncode { get; set; }

    public decimal? DecReceivedQty { get; set; }

    public decimal? DecReceivedAmount { get; set; }

    public bool? IsActive { get; set; }

    public int? CreateBy { get; set; }

    public int? UpdateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool? IsStatus { get; set; }
}
