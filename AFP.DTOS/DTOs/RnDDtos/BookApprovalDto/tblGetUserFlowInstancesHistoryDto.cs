namespace AFP.DTOS.DTOs.RnDDtos.BookApprovalDto
{
    public class tblGetUserFlowInstancesHistoryDto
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
        public string Status { get; set; } = null!;
    }
}
