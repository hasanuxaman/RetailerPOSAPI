using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBasicInfo
{
    public long IntBasicInfoId { get; set; }

    public string StrBookcode { get; set; } = null!;

    public long IntQuantity { get; set; }

    public decimal? NumFormaBlackColor { get; set; }

    public decimal? NumFormaOneColor { get; set; }

    public decimal? NumFormaTwoColor { get; set; }

    public decimal? NumFormaThreeColor { get; set; }

    public decimal? NumFormaFourColor { get; set; }

    public decimal? NumFormaTotalColor { get; set; }

    public decimal? NumInnerBlackColor { get; set; }

    public decimal? NumInnerOneColor { get; set; }

    public decimal? NumInnerTwoColor { get; set; }

    public decimal? NumInnerThreeColor { get; set; }

    public decimal? NumInnerFourColor { get; set; }

    public decimal? NumInnerTotalColor { get; set; }

    public decimal? NumPostaniBlackColor { get; set; }

    public decimal? NumPostaniOneColor { get; set; }

    public decimal? NumPostaniTwoColor { get; set; }

    public decimal? NumPostaniThreeColor { get; set; }

    public decimal? NumPostaniFourColor { get; set; }

    public decimal? NumPostaniTotalColor { get; set; }

    public decimal? PaperWastage { get; set; }

    public decimal? SalesReturn { get; set; }

    public decimal? TotalForma { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
