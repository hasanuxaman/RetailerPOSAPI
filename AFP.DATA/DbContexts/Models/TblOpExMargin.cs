using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblOpExMargin
{
    public long IntOpExMarginId { get; set; }

    public long IntProductionCostId { get; set; }

    public long IntPreProductionCostId { get; set; }

    public long IntBookMeasurementsId { get; set; }

    public long IntBasicInfoId { get; set; }

    public string StrBookCode { get; set; } = null!;

    public decimal NumTotalCost { get; set; }

    public decimal NumQuantityAfterProductionLoss { get; set; }

    public decimal NumProductionCostPerUnit { get; set; }

    public decimal NumFinalSellingPrice { get; set; }

    public decimal NumOpExAdExpFactor { get; set; }

    public decimal NumOpExAdExpTotal { get; set; }

    public decimal NumMarketingDepartmentOverheadFactor { get; set; }

    public decimal NumMarketingDepartmentOverheadTotal { get; set; }

    public decimal NumSalesCommissionFactor { get; set; }

    public decimal NumSalesCommissionTotal { get; set; }

    public decimal NumIdevelopmentProgramCostFactor { get; set; }

    public decimal NumIdevelopmentProgramCostTotal { get; set; }

    public decimal NumCashBackCommissionFactor { get; set; }

    public decimal NumCashBackCommissionTotal { get; set; }

    public decimal NumProfitMarginFactor { get; set; }

    public decimal NumProfitMarginTotal { get; set; }

    public decimal NumReturnAdjustmentCostFactor { get; set; }

    public decimal NumReturnAdjustmentCostTotal { get; set; }

    public decimal NumPriceWithoutConsideringReturn { get; set; }

    public decimal NumOpExSubTotal { get; set; }

    public long IntUpdatedBy { get; set; }

    public long IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
