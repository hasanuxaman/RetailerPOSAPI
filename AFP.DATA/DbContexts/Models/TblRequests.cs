using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblRequests
{
    public long IntRequestId { get; set; }

    public long IntFunctionId { get; set; }

    public string StrRequestName { get; set; } = null!;

    public long IntCurrentStepNumber { get; set; }

    public long IntNextStepNumber { get; set; }

    public bool IsApproved { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime UpdatedAtDate { get; set; }

    public long CreateBy { get; set; }

    public long UpdateBy { get; set; }
}
