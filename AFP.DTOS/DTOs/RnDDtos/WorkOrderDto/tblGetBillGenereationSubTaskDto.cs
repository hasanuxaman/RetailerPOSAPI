namespace AFP.DTOS.DTOs.RnDDtos.WorkOrderDto
{
    public class tblGetBillGenereationSubTaskDto
    {
        public long WorkOrderSubTaskId { get; set; }
        public string WorkOrderNo { get; set; } = null!;
        public string WorkOrderSubTaskName { get; set; } = null!;
        public string BookCode { get; set; } = null!;
        public string BookNameEnglish { get; set; } = null!;
        public string? BookNameBangla { get; set; }
        public long SubTaskAssigneeUserId { get; set; }
        public string AssigneeUserName { get; set; } = null!;
        public DateTime WorkOrderStartTime { get; set; }
        public DateTime WorkOrderEndTime { get; set; }
        public long? BookPlanUnitId { get; set; }
        public string? BookPlanUnitName { get; set; }
        public decimal BillableAmountMin { get; set; }
        public decimal BillableAmountMax { get; set; }
    }
}
