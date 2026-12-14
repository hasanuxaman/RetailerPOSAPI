using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblFinancialYearLog
{
    public long IntFinancialYearLogId { get; set; }

    public long IntFinancialYearId { get; set; }

    public string StrFinancialYear { get; set; } = null!;

    public DateTime DteFinancialYearFrom { get; set; }

    public DateTime DteFinancialYearTo { get; set; }

    public long? IntBusinessUnitId { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
