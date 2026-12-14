using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblRequestForQuotationVendorList
{
    public int RfqVendorId { get; set; }

    public string? VendorName { get; set; }

    public int? Rfqid { get; set; }

    public string? StrRfqcode { get; set; }

    public int? IntRequisitionId { get; set; }

    public int IntVendorId { get; set; }

    public bool? IsActive { get; set; }

    public int? IntCreatedBy { get; set; }

    public int? IntUpdatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }
}
