namespace AFP.DTOS.DTOs.RnDDtos.BookPlanDto
{
    public class tblGetBookPlanSubTaskDto
    {
        public long BookPlanRowSubTaskId { get; set; }
        public long BookPlanSubTaskId{ get; set; }
        public string? BookCode { get; set; }
        public string? BookNameEnglish { get; set; }
        public string? BookNameBangla { get; set; }
        public string? BookPlanSubTaskName { get; set; }
        public long SubTaskAssigneeUserId { get; set; }
        public string? AssigneeUserName { get; set; }
        public decimal? AssignAmount { get; set; }
        public long? BookPlanUnitId { get; set; }
        public string? BookPlanUnitName { get; set; }
        public DateTime SubTaskStartTime { get; set; }
        public DateTime SubTaskEndTime { get; set; }
        public string CurrentStatus { get; set; } = null!;
        public bool? IsDone { get; set; }
        public bool? IsPause { get; set; }
        public bool? IsAccept { get; set; }
        public bool? IsStatus { get; set; }
        public bool? IsGroupLeader { get; set; }
        //public bool? IsBookPlanRowAccepted { get; set; }
        public long? CreatedBy { get; set; }
        public string? Comment { get; set; }
    }
}
