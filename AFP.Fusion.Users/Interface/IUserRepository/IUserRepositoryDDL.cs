using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.UserDtos.MenuDto;

namespace AFP.Fusion.User.Interface.IUserRepository
{
    public interface IUserRepositoryDDL
    {
        public Task<List<CommonDDLModel>> GetUserDDL();
        public Task<List<CommonDDLModel>> GetNatureOfEmploymentDDL();
        public Task<List<CommonDDLModel>> GetUserPositionDDL();
        public Task<List<CommonDDLModel>> GetBusinessUnitDDL(long? sbuTypeId);
        public Task<List<CommonDDLModel>> GetDivisionDDL();
        public Task<List<CommonDDLModel>> GetDepartmentDDL();
        public Task<List<CommonDDLModel>> GetDesignationDDL();
        public Task<List<CommonDDLModel>> GetSectionDDL();
        public Task<List<CommonDDLModel>> GetSubSectionDDL();
        public Task<List<CommonDDLModel>> GetReportingToDDL();
        public Task<List<tblModuleDDL>> GetNavigationModuleDDL();
        public Task<List<CommonDDLModel>> GetNavigationCollapseMenuDDL(long moduleId);
        public Task<List<CommonDDLModel>> GetRoleDDL();
        public Task<List<CommonDDLModel>> GetUserGroupDDL(string? groupType);
        public Task<List<CommonDDLModel>> GetApprovalFlowStatusDDL();
        public Task<List<CommonDDLModel>> GetApprovalFlowDDL();
        public Task<List<CommonDDLModel>> GetUserBankInfo(long userId);
        public Task<List<CommonDDLModel>> GetUserBankAccountNoById(long bankId, long userId);
        public Task<List<CommonDDLModel>> GetSystemRoleNameDDL();
    }
}
