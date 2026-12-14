namespace AFP.DTOS.DTOs.RnDDtos.BookPlanDto
{
    public class tblCreateBookBookPlanHeaderDto
    {
        public long? BookPlanHeaderId { get; set; }
        public string? BookCode { get; set; }
        public string? PlanId { get; set; }
        public decimal? PlannedForma { get; set; }
        public long? BookSizeId { get; set; }
        public long? PlannedPage { get; set; }
        public long? PaperSizeId { get; set; }
        public long? BusinessUnitId { get; set; }
        public long? BookSettingsId { get; set; }
        public long UpdatedBy { get; set; }
        public List<tblBookPlanRowDto>? BookPlanTasks { get; set; }

    }

    public partial class tblBookPlanRowDto
    {
        public long BookPlanRowId { get; set; }
        public long BookPlanHeaderId { get; set; }
        public long BookPlanTaskId { get; set; }
        public long AssigneeUserId { get; set; }
        public DateTime BookPlanStartTime { get; set; }
        public DateTime BookPlanEndTime { get; set; }
        public string? CurrentStatus { get; set; }
        public bool? IsDone { get; set; }
        public bool? IsPause { get; set; }
        public bool? IsAccept { get; set; }
        public string? Comment { get; set; }
    }

}
