using System;
using System.Collections.Generic;

namespace ALF_Fusion.DbContextsOldERP.ModelsOldERP;

public partial class LiReturnStock
{
    public string BookAcCode { get; set; } = null!;

    public int? StockQuantity { get; set; }

    public virtual LiBookVersionInfo BookAcCodeNavigation { get; set; } = null!;
}
