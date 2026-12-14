using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblContactPerson__
{
    public int IntContactPersonId { get; set; }

    public int IntVendorSupplierId { get; set; }

    public string StrName { get; set; } = null!;

    public long BintPhoneNumber { get; set; }

    public string? StrEmail { get; set; }

    public string? StrDesignation { get; set; }

    public DateTime DtCreateDate { get; set; }

    public string StrCreateBy { get; set; } = null!;

    public DateTime DtUpdateDate { get; set; }

    public string StrUpdateBy { get; set; } = null!;

    public bool BitIsActive { get; set; }
}
