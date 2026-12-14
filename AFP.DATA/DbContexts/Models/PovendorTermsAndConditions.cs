using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class PovendorTermsAndConditionsDto
{
    public int IntId { get; set; }

    public int? IntPoid { get; set; }

    public int? IntVendorId { get; set; }

    public string? TermAndCondition { get; set; }

    public int? CreateBy { get; set; }

    public int? UpdateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }
}
