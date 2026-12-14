using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblFunctions
{
    public long IntFunctionId { get; set; }

    public string StrFunctionName { get; set; } = null!;

    public string? StrDescription { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime UpdatedDate { get; set; }

    public long CreateBy { get; set; }

    public long UpdateBy { get; set; }
}
