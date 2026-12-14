namespace AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto
{
    public class tblApprovalFlowStatusDto
    {
        public long FlowStatusId { get; set; }

        public string? FlowStatusName { get; set; }

        public string? FlowStatusCode { get; set; }
        public long StatusUsages { get; set; }
        public long? UpdatedBy { get; set; }
    }

}
