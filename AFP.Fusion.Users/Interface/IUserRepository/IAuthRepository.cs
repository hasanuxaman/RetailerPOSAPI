using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.UserDtos.AuthDto;

namespace AFP.Fusion.User.Interface.IUserRepository
{
    public interface IAuthRepository
    {
        public Task<tblLoginDto> Login(UserCredentialsDto credentials,string ipAddress);
        public Task<MessageHelperModel> GetUser(long userId);
        public Task<string> ComputeSha256Hash(string strUserPassword);
        public Task<MessageResponseModel> ChangePassword(tblChangePasswordDto changePasswordDto);
        public Task<MessageResponseModel> Logout(long userId, string? deviceId);
    }
}
