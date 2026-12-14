using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblUserBankInfoLog
{
    public long IntUserBankLogId { get; set; }

    public long IntUserBankId { get; set; }

    public long IntUserId { get; set; }

    public string? StrBankAccountName { get; set; }

    public string StrBankAccountNumber { get; set; } = null!;

    public long IntBankId { get; set; }

    public string? StrBranchName { get; set; }

    public string? StrAccountMobileNo { get; set; }

    public long IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }
}
