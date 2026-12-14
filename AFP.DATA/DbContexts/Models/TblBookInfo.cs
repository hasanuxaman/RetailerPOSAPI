using System;
using System.Collections.Generic;

namespace AFP.DATA.DbContexts.Models;

public partial class TblBookInfo
{
    public long IntBookId { get; set; }

    public string StrBookNameEnglish { get; set; } = null!;

    public string? StrBookNameBangla { get; set; }

    public string StrBookCode { get; set; } = null!;

    public string? StrMainBookCode { get; set; }

    public string? StrOldBookCode { get; set; }

    public long IntBusinessUnitId { get; set; }

    public long IntBookOptionId { get; set; }

    public long IntBookModeId { get; set; }

    public long? IntRnDsectionId { get; set; }

    public long? IntProjectSeriesId { get; set; }

    public long? IntSubProjectId { get; set; }

    public long IntBookCategoryId { get; set; }

    public long? IntBookClassId { get; set; }

    public long IntBookTypeId { get; set; }

    public long? IntBookGroupId { get; set; }

    public long IntPrintColor { get; set; }

    public long? IntEditionVersion { get; set; }

    public long? IntEditionYearId { get; set; }

    public long? IntExamYearId { get; set; }

    public long? IntSubjectId { get; set; }

    public long? IntPaperId { get; set; }

    public long? IntVolumeId { get; set; }

    public long? IntPartId { get; set; }

    public long IntBookSourceId { get; set; }

    public long IntBonusCategoryId { get; set; }

    public long IntUpdatedBy { get; set; }

    public long? IntCreatedBy { get; set; }

    public DateTime? DteUpdatedDate { get; set; }

    public DateTime? DteCreatedDate { get; set; }

    public bool? IsStatus { get; set; }

    public bool? IsActive { get; set; }

    public long? IntPublisherId { get; set; }

    public long? IntCountryId { get; set; }

    public bool? IsPasting { get; set; }

    public bool? IsProduction { get; set; }

    public bool? IsGroupBook { get; set; }

    public bool? IsStartCosting { get; set; }

    public bool? IsSingleCosting { get; set; }

    public bool? IsInGroupBook { get; set; }
}
