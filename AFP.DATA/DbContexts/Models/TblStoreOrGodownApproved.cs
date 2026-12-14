using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblStoreOrGodownApproved
{
    public int IntStoreOrGodownId { get; set; }

    public string? StrStoreCode { get; set; }

    public string? StrStoreName { get; set; }

    public string? StrStoreAddress { get; set; }

    public int? IntBusinessUnit { get; set; }

    public string? StrStoreType { get; set; }

    public int? IntRequsitionTypeId { get; set; }

    public string? StrStoreArea { get; set; }

    public string? StrDescription { get; set; }

    public DateTime? CreateDate { get; set; }

    public int? IntCreateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public int? UpdateBy { get; set; }
}
