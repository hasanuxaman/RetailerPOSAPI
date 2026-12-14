using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblQualityAssurance
{
    public int Qaid { get; set; }

    public int? Rfqid { get; set; }

    public int? Csid { get; set; }

    public int? Poid { get; set; }

    public string? Qastatus { get; set; }

    public string? Comments { get; set; }

    public int? Createby { get; set; }

    public int? UpdateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool? IsActive { get; set; }

    public int? Prid { get; set; }
}
