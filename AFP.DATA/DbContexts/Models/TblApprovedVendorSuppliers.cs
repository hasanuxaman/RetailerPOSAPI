using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblApprovedVendorSuppliers
{
    public int IntId { get; set; }

    public bool IsVendor { get; set; }

    public bool IsSupplier { get; set; }

    public int IntBusinessUnit { get; set; }

    public string StrBusinessName { get; set; } = null!;

    public string StrVendorCode { get; set; } = null!;

    public int IntBusinessType { get; set; }

    public int IntMarketPlace { get; set; }

    public string StrAddress { get; set; } = null!;

    public string StrPhoneNumber { get; set; } = null!;

    public string StrEmail { get; set; } = null!;

    public string StrBankDetail { get; set; } = null!;

    public string StrTaxInfo { get; set; } = null!;

    public string StrVatInfo { get; set; } = null!;

    public string StrServiceLength { get; set; } = null!;

    public string StrContractOrAgreementNo { get; set; } = null!;

    public string StrTradeLicence { get; set; } = null!;

    public int IntProcurementFor { get; set; }

    public string StrBusiOwnerName { get; set; } = null!;

    public string StrBusiOwnerPhoneNumber { get; set; } = null!;

    public string StrBusiOwnerEmail { get; set; } = null!;

    public int CreateBy { get; set; }

    public int UpdateBy { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime UpdateDate { get; set; }

    public bool IsStatus { get; set; }

    public bool IsActive { get; set; }
}
