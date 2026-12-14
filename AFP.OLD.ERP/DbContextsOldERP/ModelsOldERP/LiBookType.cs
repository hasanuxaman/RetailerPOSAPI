using System;
using System.Collections.Generic;

namespace ALF_Fusion.DbContextsOldERP.ModelsOldERP;

public partial class LiBookType
{
    public int BookTypeId { get; set; }

    public string? BookType { get; set; }

    public string? BookTypeCode { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int ModifiedBy { get; set; }

    public DateTime ModifiedDate { get; set; }

    public string? BType { get; set; }

    public int? Sl { get; set; }
}
