using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBookPageInfo
{
    public long IntBookPageInfoId { get; set; }

    public string StrBookCode { get; set; } = null!;

    public decimal? NumPageInner1 { get; set; }

    public decimal? NumPageInner2 { get; set; }

    public decimal? NumPageSuggesttion { get; set; }

    public decimal? NumPageIndex { get; set; }

    public decimal NumPageMainPart { get; set; }

    public decimal? NumPageLastPart { get; set; }

    public decimal? NumTotalPage { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
