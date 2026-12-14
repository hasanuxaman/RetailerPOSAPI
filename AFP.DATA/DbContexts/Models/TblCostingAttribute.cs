using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblCostingAttribute
{
    public long IntCostingAttributeId { get; set; }

    public decimal NumAttribute { get; set; }

    public string StrType { get; set; } = null!;

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public long? IntBusinessUnitId { get; set; }
}
