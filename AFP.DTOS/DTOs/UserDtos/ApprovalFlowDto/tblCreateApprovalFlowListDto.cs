using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto
{
    public class tblCreateApprovalFlowListDto
    {
        public long FlowId { get; set; }
        [Required]
        [RegularExpression(@"^[^\s].*$", ErrorMessage = "FlowName cannot start with a space.")]
        public string? FlowName { get; set; }
        public string? FlowCode { get; set; }
        public string? FlowDescription { get; set; }
        public long? UpdatedBy { get; set; }
        public List<tblStepsList>? Status { get; set; }
    }
    public class tblStepsList
    {
        [Required]
        public long FlowStatusId { get; set; }
        [Required]
        public long FlowStatusLevel { get; set; }
        public bool IsFinalLevel { get; set; }
        [Required]
        [RegularExpression("user|group|role", ErrorMessage = "AssignedType must be 'user', 'group', or 'role'.")]
        public string? AssignedType { get; set; }
        [Required]
        public long AssignedMemberId { get; set; }
        public bool IsUpdate { get; set; } = false;
        public bool IsApprove { get; set; }
        public bool IsReject { get; set; }
        public bool IsCancel { get; set; }
    }
}