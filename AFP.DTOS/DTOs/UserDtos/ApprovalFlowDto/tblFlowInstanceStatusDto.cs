namespace AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto
{
    public class tblFlowInstanceStatusDto
    {
        public long FlowInstanceId { get; set; }
        public long FlowHeaderId { get; set; }
        public string FlowName { get; set; }
        public long CurrentStepId { get; set; }
        public string CurrentStepName { get; set; }
        public long CurrentStepLevel { get; set; }
        public string Status { get; set; }
        public long CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public DateTime CreatedDate { get; set; }
        public long LastUpdatedBy { get; set; }
        public string LastUpdatedByName { get; set; }
        public DateTime LastUpdatedDate { get; set; }
        public bool IsActive { get; set; }
        public string CurrentAssignedTo { get; set; }
        public string NextStepName { get; set; }
    }
}

