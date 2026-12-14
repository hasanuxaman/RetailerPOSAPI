using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblProductionCostDetails
{
    public long IntProductionCostDetailId { get; set; }

    public long IntProductionCostId { get; set; }

    public string StrCostType { get; set; } = null!;

    public decimal NumFactor { get; set; }

    public decimal NumQuantity { get; set; }

    public decimal NumUnitCost { get; set; }

    public decimal NumTotal { get; set; }

    public long IntUpdatedBy { get; set; }

    public long IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
