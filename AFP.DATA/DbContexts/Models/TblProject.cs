using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblProject
{
    public long IntProjectId { get; set; }

    public string StrProjectNameEnglish { get; set; } = null!;

    public string? StrProjectNameBangla { get; set; }

    public string? StrYearlyProjectId { get; set; }

    public DateTime? DteTentativeStartDate { get; set; }

    public DateTime? DteRndDeliveryDate { get; set; }

    public DateTime? DteCndDeliveryDate { get; set; }

    public DateTime? DteProductionDeliveryDate { get; set; }

    public DateTime? DteTentativeEndDate { get; set; }

    public long IntProjectSeriesId { get; set; }

    public long IntFinancialYearId { get; set; }

    public long IntBusinessUnitId { get; set; }

    public long? IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsStatus { get; set; }

    public bool? IsActive { get; set; }

    public string? StrComment { get; set; }
}
