namespace AFP.DTOS.DTOs.RnDDtos.WorkOrderDto
{
    public class tblCreateWorkOrderDto
    {
        public long BookPlanHeaderId { get; set; }
        public long BookPlanRowId { get; set; }
        public string BookCode { get; set; } = null!;
        public long UpdatedBy { get; set; }

        public List<tblCreateWorkOrderSubTaskAssigneeUserInfoDto> WorkOrderSubTasks { get; set; } = null!;
    }

    public class tblCreateWorkOrderSubTaskAssigneeUserInfoDto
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
