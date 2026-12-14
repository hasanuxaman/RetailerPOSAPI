using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblRequestForQuotation
{
    public int Rfqid { get; set; }

    public string? StrRfqcode { get; set; }

    public int? IntRequisitionId { get; set; }

    public int? IntProcurrerId { get; set; }

    public bool? IsActive { get; set; }

    public int? IntCreatedBy { get; set; }

    public int? IntUpdatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }
}
