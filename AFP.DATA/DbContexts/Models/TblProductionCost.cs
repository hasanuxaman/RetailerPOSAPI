using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblProductionCost
{
    public long IntProductionCostId { get; set; }

    public long IntPreProductionCostId { get; set; }

    public long IntBookMeasurementsId { get; set; }

    public long IntBasicInfoId { get; set; }

    public string StrBookCode { get; set; } = null!;

    public decimal NumTotalProductionCost { get; set; }

    public long IntUpdatedBy { get; set; }

    public long IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
