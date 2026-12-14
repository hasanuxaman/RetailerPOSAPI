using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblItemMaster
{
    public int IntItemMasterId { get; set; }

    public int? IntReqositionFor { get; set; }

    public string? StrItemMasterCode { get; set; }

    public string? StrItemMasterName { get; set; }

    public string? StrDescription { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? CreateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? UpdateBy { get; set; }

    public bool? IsActive { get; set; }
}
