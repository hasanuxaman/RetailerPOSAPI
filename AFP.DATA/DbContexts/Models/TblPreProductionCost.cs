using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblPreProductionCost
{
    public long IntPreProductionCostId { get; set; }

    public long IntBookMeasurementsId { get; set; }

    public long IntBasicInfoId { get; set; }

    public string StrBookCode { get; set; } = null!;

    public decimal NumWritingQuantity { get; set; }

    public decimal NumWritingUnitCost { get; set; }

    public decimal NumWritingTotal { get; set; }

    public decimal NumEditingQuantity { get; set; }

    public decimal NumEditingUnitCost { get; set; }

    public decimal NumEditingTotal { get; set; }

    public decimal NumProofReadingQuantity { get; set; }

    public decimal NumProofReadingUnitCost { get; set; }

    public decimal NumProofReadingTotal { get; set; }

    public decimal NumComputerPhotocopyQuantity { get; set; }

    public decimal NumComputerPhotocopyUnitCost { get; set; }

    public decimal NumComputerPhotocopyTotal { get; set; }

    public decimal NumLetterSettingQuantity { get; set; }

    public decimal NumLetterSettingUnitCost { get; set; }

    public decimal NumLetterSettingTotal { get; set; }

    public decimal NumInnerDesignQuantity { get; set; }

    public decimal NumInnerDesignUnitCost { get; set; }

    public decimal NumInnerDesignTotal { get; set; }

    public decimal NumPastingQuantity { get; set; }

    public decimal NumPastingUnitCost { get; set; }

    public decimal NumPastingTotal { get; set; }

    public decimal NumDesigningCoverQuantity { get; set; }

    public decimal NumDesigningCoverUnitCost { get; set; }

    public decimal NumDesigningCoverTotal { get; set; }

    public decimal NumRnDoverheadQuantity { get; set; }

    public decimal NumRnDoverheadUnitCost { get; set; }

    public decimal NumRnDoverheadTotal { get; set; }

    public decimal NumPreProductionTotalCost { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
