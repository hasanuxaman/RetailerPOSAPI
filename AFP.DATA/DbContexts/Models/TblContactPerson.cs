using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblContactPerson
{
    public int IntContactPersonId { get; set; }

    public string? StrVendorSupplierCode { get; set; }

    public string? StrName { get; set; }

    public string? StrPhoneNumber { get; set; }

    public string? StrEmail { get; set; }

    public string? StrDesignation { get; set; }

    public int? IntCreateBy { get; set; }

    public int? IntUpdateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool? IsActive { get; set; }
}
