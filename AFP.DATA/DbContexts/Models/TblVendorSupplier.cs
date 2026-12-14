using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblVendorSupplier
{
    public int IntId { get; set; }

    public bool? IsVendor { get; set; }

    public bool? IsSupplier { get; set; }

    public int? IntBusinessUnit { get; set; }

    public string? StrBusinessName { get; set; }

    public string? StrVendorCode { get; set; }

    public int? IntBusinessType { get; set; }

    public int? IntMarketPlace { get; set; }

    public string? StrAddress { get; set; }

    public string? StrPhoneNumber { get; set; }

    public string? StrEmail { get; set; }

    public string? StrBankDetail { get; set; }

    public string? StrTaxInfo { get; set; }

    public string? StrVatInfo { get; set; }

    public string? StrServiceLength { get; set; }

    public string? StrContractOrAgreementNo { get; set; }

    public string? StrTradeLicence { get; set; }

    public int? IntProcurementFor { get; set; }

    public string? StrBusiOwnerName { get; set; }

    public string? StrBusiOwnerPhoneNumber { get; set; }

    public string? StrBusiOwnerEmail { get; set; }

    public int? CreateBy { get; set; }

    public int? UpdateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? UpdateDate { get; set; }

    public bool? IsActive { get; set; }
}
