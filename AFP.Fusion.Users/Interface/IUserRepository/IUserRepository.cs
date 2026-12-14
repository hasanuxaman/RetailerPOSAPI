using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.UserDtos.AuthDto;
using AFP.DTOS.DTOs.UserDtos.UserAttributDto;
using AFP.DTOS.DTOs.UserDtos.UserInfoDto;

namespace AFP.Fusion.User.Interface.IUserRepository
{
    public interface IUserRepository
    {
        public Task<MessageResponseModel> CreateUser(tblCreateUserDto user);
        public Task<List<tblUserInfoDto>> GetAllUserInfo(long? SBUId, List<long>? natureOfEmploymentIdList);//, string? viewOrder, long pageSize, long pageNumber);
        public Task<MessageResponseModel> UpdateUser(tblUserInfoDto user);
        public Task<MessageResponseModel> DeleteUser(tblUserStatusUpdateDto userDelete);
        public Task<MessageResponseModel> UserStatus(tblUserStatusUpdateDto userStatus);
        public Task<MessageResponseModel> UserUnlock(SoftDeleteModel userUnlock);
        public Task<string> ResetUserPassword(tblPasswordResetDto resetUser);
        public Task<MessageResponseModel> GetUserInfoById(long userId);
        public Task<MessageResponseModel> CreateNatureOfEmployment(tblOrganizationalUnitDto noe);
        public Task<MessageResponseModel> UpdateNatureOfEmployment(tblOrganizationalUnitDto updateNOE);
        public Task<MessageResponseModel> DeleteNatureOfEmployment(tblOrganizationalUnitDto deleteNOE);
        public Task<MessageResponseModel> CreateBusinessUnit(tblOrganizationalUnitDto bu);
        public Task<MessageResponseModel> UpdateBusinessUnit(tblOrganizationalUnitDto bu);
        public Task<MessageResponseModel> DeleteBusinessUnit(tblOrganizationalUnitDto bu);
        public Task<MessageResponseModel> CreateDivision(tblOrganizationalUnitDto division);
        public Task<MessageResponseModel> UpdateDivision(tblOrganizationalUnitDto division);
        public Task<MessageResponseModel> DeleteDivision(tblOrganizationalUnitDto division);
        public Task<MessageResponseModel> CreateDepartment(tblOrganizationalUnitDto dept);
        public Task<MessageResponseModel> UpdateDepartment(tblOrganizationalUnitDto dept);
        public Task<MessageResponseModel> DeleteDepartment(tblOrganizationalUnitDto dept);
        public Task<MessageResponseModel> CreatePosition(tblOrganizationalUnitDto position);
        public Task<MessageResponseModel> UpdatePosition(tblOrganizationalUnitDto position);
        public Task<MessageResponseModel> DeletePosition(tblOrganizationalUnitDto position);
        public Task<MessageResponseModel> CreateDesignation(tblOrganizationalUnitDto designation);
        public Task<MessageResponseModel> UpdateDesignation(tblOrganizationalUnitDto designation);
        public Task<MessageResponseModel> DeleteDesignation(tblOrganizationalUnitDto designation);
        public Task<MessageResponseModel> CreateSection(tblOrganizationalUnitDto section);
        public Task<MessageResponseModel> UpdateSection(tblOrganizationalUnitDto section);
        public Task<MessageResponseModel> DeleteSection(tblOrganizationalUnitDto section);
        public Task<MessageResponseModel> CreateSubsection(tblOrganizationalUnitDto subsection);
        public Task<MessageResponseModel> UpdateSubsection(tblOrganizationalUnitDto subsection);
        public Task<MessageResponseModel> DeleteSubsection(tblOrganizationalUnitDto subsection);
        //public Task<MessageResponseModel> FileUploader(tblFileUploaderDto fileInfo);
    }
}
