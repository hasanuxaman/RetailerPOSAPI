using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblApiHit
{
    public long IntApiHitId { get; set; }

    public string StrPath { get; set; } = null!;

    public long IntHitCount { get; set; }
}
