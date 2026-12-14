using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblPastingFormaInfo
{
    public long IntPastingFormaInfoId { get; set; }

    public string StrBookCode { get; set; } = null!;

    public decimal NumBlackColor { get; set; }

    public decimal NumOneColor { get; set; }

    public decimal NumTwoColor { get; set; }

    public decimal NumThreeColor { get; set; }

    public decimal NumFourColor { get; set; }

    public decimal NumTotalColor { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
