namespace AFP.DTOS.DTOs.RnDDtos
{
    public class tblCreateProjetDto
    {
        public long ProjectId { get; set; }
        public string ProjectNameEnglish { get; set; } = null!;
        public string? ProjectNameBangla { get; set; }
        public DateTime? TentativeStartDate { get; set; }
        public DateTime? RndDeliveryDate { get; set; }
        public DateTime? CndDeliveryDate { get; set; }
        public DateTime? ProductionDeliveryDate { get; set; }
        public DateTime? TentativeEndDate { get; set; }
        public long ProjectSeriesId { get; set; }
        public long FinancialYearId { get; set; }
        public long BusinessUnitId { get; set; }
        public long? UpdatedBy { get; set; }
        public string? Comment { get; set; }
    }
}
