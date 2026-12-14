using System.ComponentModel.DataAnnotations;

namespace AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto
{
    public class tblGetApprovalFlowListByIdDto
    {
        public long FlowId { get; set; }
        [Required]
        [RegularExpression(@"^[^\s].*$", ErrorMessage = "FlowName cannot start with a space.")]
        public string? FlowName { get; set; }
        public string? FlowCode { get; set; }
        public string? FlowDescription { get; set; }
        public long? UpdatedBy { get; set; }
        public List<tblUserStepsList>? Status { get; set; }
    }
    public class tblUserStepsList
    {
        public long FlowStepsListRowId { get; set; }
        [Required]
        public long FlowStatusId { get; set; }
        public string? FlowStatusName { get; set; }
        [Required]
        public long FlowStatusLevel { get; set; }
        public long? FlowUserStepsRowId { get; set; }
        public bool IsFinalLevel { get; set; }
        [Required]
        [RegularExpression("user|group|role", ErrorMessage = "AssignedType must be 'user', 'group', or 'role'.")]
        public string? AssignedType { get; set; }
        public string? AssignedName { get; set; }
        [Required]
        public long AssignedMemberId { get; set; }
        public bool IsUpdate { get; set; }
        public bool IsApprove { get; set; }
        public bool IsReject { get; set; }
        public bool IsCancel { get; set; }
        public bool IsRemove { get; set; }
    }
}
