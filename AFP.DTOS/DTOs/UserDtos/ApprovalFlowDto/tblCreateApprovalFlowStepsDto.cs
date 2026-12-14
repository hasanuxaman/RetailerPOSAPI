namespace AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto
{
    public class tblCreateApprovalFlowStepsDto
    {
        public long ApprovalFlowId { get; set; }
        public long? TotalSteps { get; set; }
        //public long? StartStatusId { get; set; }
        //public long? StartStatusLevel { get; set; }
        //public string? StartStatusName { get; set; }
        public long? FinalStatusId { get; set; }
        //public long? FinalStatusLevel { get; set; }
        //public string? FinalStatusName { get; set; }
        //public bool IsFinalLevel { get; set; }

        public List<tblStepsStatusList>? Status { get; set; }
    }
    public class tblStepsStatusList
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? StatusLevel { get; set; }

    }
}
