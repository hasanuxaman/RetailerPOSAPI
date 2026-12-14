using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblCostingPhaseTracking
{
    public long IntPhaseTrackingId { get; set; }

    public string StrBookCode { get; set; } = null!;

    public string StrCurrentTab { get; set; } = null!;

    public string StrNextTab { get; set; } = null!;

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
