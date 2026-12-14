using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblProcurementType
{
    public int ProcurementTypeId { get; set; }

    public string ProcurementTypeName { get; set; } = null!;

    public string? Description { get; set; }

    public int DepartmentId { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? CreateBy { get; set; }

    public string? UpdateBy { get; set; }

    public bool? IsActive { get; set; }
}
