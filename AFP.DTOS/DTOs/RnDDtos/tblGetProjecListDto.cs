namespace AFP.DTOS.DTOs.RnDDtos
{
    public class tblGetProjecListDto
    {
        public long ProjectId { get; set; }
        public string? FinancialYear { get; set; }
        public string? BusinessUnitName { get; set; }
        public string? ProjectSeriesName { get; set; }
        public string? ProjectNameEnglish { get; set; }
        public string? ProjectNameBangla { get; set; }
        public string? YearlyProjectId { get; set; }
        public DateTime? TentativeStartDate { get; set; }
        public DateTime? RndDeliveryDate { get; set; }
        public DateTime? CndDeliveryDate { get; set; }
        public DateTime? ProductionDeliveryDate { get; set; }
        public DateTime? TentativeEndDate { get; set; }
        public long ProjectSeriesId { get; set; }
        public long FinancialYearId { get; set; }
        public long BusinessUnitId { get; set; }
        public string? Comment { get; set; }
    }
}
