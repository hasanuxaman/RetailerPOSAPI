namespace AFP.DTOS.DTOs.RnDDtos.BookPlanDto
{
    public class tblGetBookAllTaskByCodeDto
    {
        public long? BookPlanHeaderId { get; set; }
        public string? BookCode { get; set; }
        public string? BookPlanId { get; set; }
        public decimal? BookPlannedForma { get; set; }
        public long? BookSizeId { get; set; }
        public string? BookSize { get; set; }
        public long? BookPlannedPage { get; set; }
        public long? BookPaperSizeId { get; set; }
        //public string? BookPaperSize { get; set; }
        public string? BookCurrentStatus { get; set; }
        public List<tblGetBookPlanTaskByCodeDto>? BookPlanTasks { get; set; }
    }
    public class tblGetBookPlanTaskByCodeDto
    {
        public long BookPlanRowId { get; set; }
        public string? BookCode { get; set; }
        public long BookPlanTaskId { get; set; }
        public string? BookPlanTaskName { get; set; }
        public long TaskAssigneeUserId { get; set; }
        public string? TaskAssigneeUserName { get; set; }
        public DateTime BookPlanTaskStartTime { get; set; }
        public DateTime BookPlanTaskEndTime { get; set; }
        public string? TaskCurrentStatus { get; set; }
        public bool? IsDone { get; set; }
        public bool? IsPause { get; set; }
        public bool? IsAccept { get; set; }
        public List<tblGetBookPlanSubTaskByCodeDto>? BookPlanSubTasks { get; set; }
        public List<tblGetWorkOrderSubTaskByCodeDto>? WorkOrderSubTasks { get; set; }
    }

    public class tblGetBookPlanSubTaskByCodeDto
    {
        public long BookPlanRowSubTaskId { get; set; }
        public long BookPlanSubTaskId { get; set; }
        public string? BookCode { get; set; }
        public string RnDsectionName { get; set; } = null!;
        public string? BookPlanSubTaskName { get; set; }
        public long SubTaskAssigneeUserId { get; set; }
        public string? SubTaskAssigneeUserName { get; set; }
        public decimal? AssignAmount { get; set; }
        public long? BookPlanUnitId { get; set; }
        public string? BookPlanUnitName { get; set; }
        public DateTime SubTaskStartTime { get; set; }
        public DateTime SubTaskEndTime { get; set; }
        public string SubTaskCurrentStatus { get; set; } = null!;
        public bool? IsDone { get; set; }
        public bool? IsPause { get; set; }
        public bool? IsAccept { get; set; }
        public bool? IsStatus { get; set; }
    }

    public class tblGetWorkOrderSubTaskByCodeDto
    {
        public long WorkOrderSubTaskId { get; set; }
        public long BookPlanWorkSubTaskId { get; set; }//BookPlanSubTaskId
        public string? BookCode { get; set; }
        public string RnDsectionName { get; set; } = null!;
        public string WorkOrderNo { get; set; } = null!;
        public string? WorkOrderSubTaskName { get; set; }
        public long SubTaskAssigneeUserId { get; set; }
        public string? SubTaskAssigneeUserName { get; set; }
        public string? UserNatureOfEmploymentName { get; set; }
        public decimal? AssignAmount { get; set; }
        public long? WorkOrderUnitId { get; set; }
        public string? WorkOrderUnitName { get; set; }
        public DateTime SubTaskStartTime { get; set; }
        public DateTime SubTaskEndTime { get; set; }
        public string SubTaskCurrentStatus { get; set; } = null!;
        public bool? IsDone { get; set; }
        public bool? IsPause { get; set; }
        public bool? IsAccept { get; set; }
        public bool? IsStatus { get; set; }
    }
}
