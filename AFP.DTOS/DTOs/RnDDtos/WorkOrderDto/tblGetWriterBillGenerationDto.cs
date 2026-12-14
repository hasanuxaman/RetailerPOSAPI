namespace AFP.DTOS.DTOs.RnDDtos.WorkOrderDto
{
    public class tblGetWriterBillGenerationDto
    {
        public string BookCode { get; set; } = null!;
        public string WorkOrderNo { get; set; } = null!;
        public string WorkOrderSubTaskName { get; set; } = null!;
        public string BillNo { get; set; } = null!;
        public string AssigneeUserName { get; set; } = null!;
        public DateTime WorkOrderStartTime { get; set; }
        public DateTime WorkOrderEndTime { get; set; }
        public string? BookPlanUnitName { get; set; }
        public decimal? AcceptedWork { get; set; }
        public decimal? BillAmountMin { get; set; }
        public decimal? BillAmountMax { get; set; }
        public decimal AdvisedAmount { get; set; }
        public string? Comment { get; set; }

    }
}
