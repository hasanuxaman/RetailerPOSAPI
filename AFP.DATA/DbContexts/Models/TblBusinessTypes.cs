using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBusinessTypes
{
    public int BusinessTypeId { get; set; }

    public string BusinessTypeName { get; set; } = null!;

    public string? Description { get; set; }

    public int? CreateBy { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool? IsActive { get; set; }
}
