namespace AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto
{
    public class tblGetApprovalFlowRelationDto
    {
        public long FlowId { get; set; }
        public string? FlowName { get; set; }
        public string? FlowCode { get; set; }
        public long? TotalStatus { get; set; }
        public long TotalSteps { get; set; }

    }
}
