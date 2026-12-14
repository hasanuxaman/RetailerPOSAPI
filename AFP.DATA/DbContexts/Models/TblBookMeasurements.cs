using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBookMeasurements
{
    public long IntBookMeasurementsId { get; set; }

    public long IntBasicInfoId { get; set; }

    public string StrBookCode { get; set; } = null!;

    public long IntPaperCategoryId { get; set; }

    public long IntPaperTypeId { get; set; }

    public long IntPaperSizeId { get; set; }

    public long IntPaperGsmid { get; set; }

    public long IntPaperSettingsId { get; set; }

    public long IntInnerCategoryId { get; set; }

    public long IntInnerTypeId { get; set; }

    public long IntInnerSizeId { get; set; }

    public long IntInnerGsmid { get; set; }

    public long IntInnerSettingsId { get; set; }

    public long IntPostaniCategoryId { get; set; }

    public long IntPostaniTypeId { get; set; }

    public long IntPostaniSizeId { get; set; }

    public long IntPostaniGsmid { get; set; }

    public long IntPostaniSettingsId { get; set; }

    public long IntCoverCategoryId { get; set; }

    public long IntCoverTypeId { get; set; }

    public long IntCoverSizeId { get; set; }

    public long IntCoverGsmid { get; set; }

    public long IntCoverSettingsId { get; set; }

    public long IntCoverBindingTypeId { get; set; }

    public long IntUpdatedBy { get; set; }

    public long IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
