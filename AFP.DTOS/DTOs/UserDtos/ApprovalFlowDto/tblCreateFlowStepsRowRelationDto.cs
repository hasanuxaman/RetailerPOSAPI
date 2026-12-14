namespace AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto
{
    public class tblCreateFlowStepsRowRelationDto
    {
        public long FlowId { get; set; }
        public long UpdatedBy { get; set; }
        public List<tblStepsRowRelation>? Steps { get; set; }
    }
    public class tblStepsRowRelation
    {
        public long StepsRelationId { get; set; }
        public long CurrentLevelId { get; set; }
        public long CurrentLevel { get; set; }
        public long NextLevelId { get; set; }
        public long NextLevel { get; set; }
        public bool IsFinalLevel { get; set; }
    }
}
