using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblAgreementDetailsRow
{
    public long IntAgreementDetailsRowId { get; set; }

    public long IntAgreementHeaderId { get; set; }

    public long IntBusinessUnitId { get; set; }

    public long IntRnDsectionId { get; set; }

    public long IntBookClassId { get; set; }

    public long IntBookCategoryId { get; set; }

    public long IntBookTypeId { get; set; }

    public long IntBookPlanSubTaskId { get; set; }

    public decimal NumMinAmount { get; set; }

    public decimal NumMaxAmount { get; set; }

    public decimal? NumFlexibility { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsStatus { get; set; }

    public string? StrAgreementRuleId { get; set; }
}
