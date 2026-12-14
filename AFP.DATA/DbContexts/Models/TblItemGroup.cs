using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblItemGroup
{
    public int ItemGroupId { get; set; }

    public string ItemGroupName { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public int? CreateBy { get; set; }

    public int? UpdatedBy { get; set; }

    public bool? IsActive { get; set; }
}
