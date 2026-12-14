using Newtonsoft.Json;

namespace AFP.DTOS.DTOs.RnDDtos.PastingOrderDto
{
    public class tblReleaseForProductionDto
    {
        public long BookId { get; set; }
        public string BookNameEnglish { get; set; } = null!;
        public string? BookNameBangla { get; set; }
        public string BookCode { get; set; } = null!;
        public string? MainBookCode { get; set; }
        public string? OldBookCode { get; set; }
        public string? BusinessUnitName { get; set; }
        public string? BookOptionName { get; set; }
        public string? BookModeName { get; set; }
        public string? RnDsectionName { get; set; }
        public string? SubProjectNameEnglish { get; set; }
        public string? SubProjectNameBangla { get; set; }
        public string? BookGroupName { get; set; }
        public long? PrintColor { get; set; }
        public string? ProjectSeriesName { get; set; }
        public string? BookClassName { get; set; }
        public string? BookCategoryName { get; set; }
        public string? BookTypeName { get; set; }
        public long? EditionVersion { get; set; }
        public string? Edition { get; set; }
        public string? ExamYear { get; set; }
        public string? SubjectName { get; set; }
        public string? PaperName { get; set; }
        public string? PartName { get; set; }
        public string? VolumeName { get; set; }
        public string? BonusCategoryName { get; set; }
        public long? PublisherId { get; set; }
        public long? CountryId { get; set; }
        public long BookSourceId { get; set; }
        public string CoverAndInnerDesignStatus { get; set; } = null!;
        public string? TracingAndDeliveryStatus { get; set; }
        public bool? IsFinalized { get; set; }

    }

    public class ReleaseForProduction
    {
        [JsonProperty("release_for_production")]
        public List<PastingOrderBusinessUnit> PastingOrderBookCondition { get; set; } = null!;
    }
    public class tblTaskStatusDto
    {
        public bool? IsDone { get; set; }
        public bool? IsPause { get; set; }
        public bool? IsAccept { get; set; }
        public string StrCurrentStatus { get; set; }
    }

}
