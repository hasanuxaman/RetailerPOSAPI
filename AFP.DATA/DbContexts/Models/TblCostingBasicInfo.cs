using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblCostingBasicInfo
{
    public long IntCostingBasicInfoId { get; set; }

    public long IntBookQuantity { get; set; }

    public long IntPaperWastage { get; set; }

    public long IntSalesReturn { get; set; }

    public decimal NumTotalForma { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
