namespace AFP.DTOS.DTOs.RnDDtos.BookPlanDto
{
    public class tblCreateBookPlanSubTaskDto
    {
        public long BookPlanHeaderId { get; set; }
        public string BookCode { get; set; } = null!;
        public long BookPlanRowId { get; set; }
        public long UpdatedBy { get; set; }
        public List<tblCreateSubTaskAssigneeUserInfoDto> BookPlanSubTasks { get; set; } = null!;
    }
    public class tblCreateSubTaskAssigneeUserInfoDto
    {
        public long BookPlanTaskId { get; set; }
        public long BookPlanSubTaskId { get; set; }
        public long SubTaskAssigneeUserId { get; set; }
        public long? BookPlanUnitId { get; set; }
        public decimal? AssignAmount { get; set; }
        public DateTime SubTaskStartTime { get; set; }
        public DateTime SubTaskEndTime { get; set; }
        public string? Comment { get; set; }
    }
}
