using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.UserDtos.ApprovalFlowDto;

namespace AFP.Fusion.User.Interface.IUserRepository
{
    public interface IUserApprovalRepository
    {
        public Task<MessageResponseModel> CreateApprovalFlowStatus(tblApprovalFlowStatusDto status);
        public Task<MessageResponseModel> UpdateApprovalFlowStatus(tblApprovalFlowStatusDto status);
        public Task<MessageResponseModel> DeleteApprovalFlowStatus(tblApprovalFlowStatusDto status);
        public Task<List<tblApprovalFlowStatusDto>> GetApprovalFlowStatus();
        public Task<MessageResponseModel> CreateApprovalFlowList(tblCreateApprovalFlowListDto flow);
        public Task<tblGetApprovalFlowListByIdDto> GetApprovalFlowListById(long flowId);
        public Task<MessageResponseModel> UpdateApprovalFlowList(tblGetApprovalFlowListByIdDto flow);
        public Task<tblCreateApprovalFlowStepsDto> GetApprovalFlowSteps(long flowId);
        public Task<List<tblGetApprovalFlowListDto>> GetApprovalFlowList();
        public Task<MessageResponseModel> CreateApprovalFlowStepsRelation(tblCreateFlowStepsRowRelationDto row);
        public Task<MessageResponseModel> UpdateApprovalFlowStepsRelation(tblCreateFlowStepsRowRelationDto updateRow);
        public Task<List<tblGetApprovalFlowRelationDto>> GetApprovalFlowRelationList();
        public Task<List<tblGetFlowStepsRowRelationDto>> GetApprovalFlowRelationById(long flowId);
    }
}
