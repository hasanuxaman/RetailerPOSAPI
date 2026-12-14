using System;
using System.Collections.Generic;

namespace ALF_Fusion.DbContextsOldERP.ModelsOldERP;

public partial class LiBookVersionInfo
{
    public string BookAcCode { get; set; } = null!;

    public string BookId { get; set; } = null!;

    public string Edition { get; set; } = null!;

    public DateTime Printdate { get; set; }

    public bool IsReprinted { get; set; }

    public bool IsRebinding { get; set; }

    public decimal Price { get; set; }

    public bool IsOpeningStock { get; set; }

    public decimal Bonus { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string StatusD { get; set; } = null!;

    public decimal SpDiscount { get; set; }

    public int PricingOnQty { get; set; }

    public int SerialNo { get; set; }

    public string? ExamEn { get; set; }

    public string? ExamBn { get; set; }

    public virtual LiBookInformation Book { get; set; } = null!;

    public virtual LiReturnStock? LiReturnStock { get; set; }

    public virtual LiStock? LiStock { get; set; }
}
