namespace AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto
{
    public class tblGetFlowStepsRowRelationDto
    {
        public long StepsRelationId { get; set; }
        public long FlowId { get; set; }
        public string? FlowName { get; set; }
        public string? FlowCode { get; set; }
        public long CurrentLevelId { get; set; }
        public string? CurrentLevelName { get; set; }
        public long? CurrentLevel { get; set; }
        public long NextLevelId { get; set; }
        public string? NextLevelName { get; set; }
        public long? NextLevel { get; set; }
        public bool? IsFinalLevel { get; set; }
    }
}
