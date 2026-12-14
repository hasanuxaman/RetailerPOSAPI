using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblComparativeStatementsMasterInfo
{
    public int IntCsid { get; set; }

    public string? Cscode { get; set; }

    public int? PurchaseRequsitionId { get; set; }

    public string? PurchaseRequsitionCode { get; set; }

    public int? Rfqid { get; set; }

    public string? Rfqcode { get; set; }

    public int? CreateBy { get; set; }

    public int? UpdateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool? IsActive { get; set; }
}
