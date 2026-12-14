using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblVendorSupplier__
{
    public int IntVendorSupplierId { get; set; }

    public bool BitIsVendor { get; set; }

    public bool BitIsSupplier { get; set; }

    public string StrBusinessName { get; set; } = null!;

    public string IntBusinessType { get; set; } = null!;

    public string? StrMarketPlace { get; set; }

    public string? StrAddress { get; set; }

    public long? BintPhoneNumber { get; set; }

    public string? StrEmail { get; set; }

    public string? StrBankDetail { get; set; }

    public string? StrTaxinfo { get; set; }

    public int? IntServiceLength { get; set; }

    public string StrContractOrAgreementNo { get; set; } = null!;

    public string StrVendorCode { get; set; } = null!;

    public string StrBusinessOwnerName { get; set; } = null!;

    public long? BintBusOwnerPhoneNumber { get; set; }

    public string? StrOwnerEmail { get; set; }

    public DateTime DtCreateDate { get; set; }

    public string StrCreateBy { get; set; } = null!;

    public DateTime DtUpdateDate { get; set; }

    public string StrUpdateBy { get; set; } = null!;

    public bool BitIsActive { get; set; }
}
