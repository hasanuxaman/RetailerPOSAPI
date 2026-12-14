namespace AFP.DTOS.DTOs.RnDDtos.BookPlanDto
{
    public class tblGetBookPlanTaskListDto
    {

        public long? BookPlanHeaderId { get; set; }
        public string? BookCode { get; set; }
        public string? PlanId { get; set; }
        public decimal? PlannedForma { get; set; }
        public long? BookSizeId { get; set; }
        public string? BookSize { get; set; }
        public long BookSettingsId { get; set; }
        public string? BookSettingsName { get; set; }
        public long? PlannedPage { get; set; }
        public long? PaperSizeId { get; set; }
        public string? PaperSize { get; set; }
        public List<tblGetBookPlanRowDto>? BookPlanTasks { get; set; }
    }
    public partial class tblGetBookPlanRowDto
    {
        public long BookPlanRowId { get; set; }
        public string? BookCode { get; set; }
        public string? BookNameEnglish { get; set; }
        public string? BookNameBangla { get; set; }
        public long BookPlanTaskId { get; set; }
        public string? BookPlanTaskName { get; set; }
        public long AssigneeUserId { get; set; }
        public string? AssigneeUserName { get; set; }
        public DateTime BookPlanStartTime { get; set; }
        public DateTime BookPlanEndTime { get; set; }
        public string? CurrentStatus { get; set; }
        public bool? IsDone { get; set; }
        public bool? IsPause { get; set; }
        public bool? IsAccept { get; set; }
        public bool? IsGroupLeader { get; set; }
        public string? Comment { get; set; }
    }
}
