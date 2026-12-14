using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBillPaymentRequestApproved
{
    public int PayReqId { get; set; }

    public string? PaymentRequistCode { get; set; }

    public string? VendorName { get; set; }

    public string? BillCode { get; set; }

    public decimal? ProposedAmount { get; set; }

    public string? BankName { get; set; }

    public string? Comments { get; set; }

    public int? CreateBy { get; set; }

    public int? UpdateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool? IsStatus { get; set; }

    public bool? IsActive { get; set; }
}
