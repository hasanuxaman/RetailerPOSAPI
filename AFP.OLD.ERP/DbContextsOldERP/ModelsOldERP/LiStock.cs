using System;
using System.Collections.Generic;

namespace ALF_Fusion.DbContextsOldERP.ModelsOldERP;

public partial class LiStock
{
    public string BookAcCode { get; set; } = null!;

    public decimal StockQuantity { get; set; }

    public virtual LiBookVersionInfo BookAcCodeNavigation { get; set; } = null!;
}
