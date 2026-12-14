namespace AFP.DTOS.DTOs.RnDDtos.BookApprovalDto
{
    public class tblGetUserFlowInstancesDto
    {
        public long BookInstanceId { get; set; }
        public string BookCode { get; set; } = null!;
        public string? BookMode { get; set; }
        public string? ProjectSeries { get; set; }
        public string? BookClass { get; set; }
        public string? BookType { get; set; }
        public string? Edition { get; set; }
        public string? Subject { get; set; }
        public string? BookName { get; set; }
        public string? Paper { get; set; }
        public long FlowHeaderId { get; set; }
        public long CurrentStepId { get; set; }
        public string Status { get; set; } = null!;
        public long? StatusLevel { get; set; }
        public bool? IsFinalLevel { get; set; }
        public bool? IsUpdate { get; set; }
        public bool? IsApprove { get; set; }
        public bool? IsReject { get; set; }
        public bool? IsCancel { get; set; }
    }
}
