using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBankInfoLog
{
    public long IntBankLogId { get; set; }

    public long IntBankId { get; set; }

    public string StrBankFullName { get; set; } = null!;

    public string StrBankCode { get; set; } = null!;

    public string? StrBankSwiftcode { get; set; }

    public string? StrBankRoutingNumber { get; set; }

    public string? StrBankHeadOfficeAddress { get; set; }

    public string? StrBankContactNumber { get; set; }

    public string? StrBankEmail { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
