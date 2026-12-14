namespace AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto
{
    public class tblGetApprovalFlowListDto
    {
        public long FlowId { get; set; }
        public string? FlowName { get; set; }
        public string? FlowCode { get; set; }
        public string? FlowDescription { get; set; }
        public long TotalStatus { get; set; }
    }
}
