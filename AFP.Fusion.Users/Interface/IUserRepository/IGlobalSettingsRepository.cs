using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.UserDtos.GlobalSettingsDto;

namespace AFP.Fusion.User.Interface.IUserRepository
{
    public interface IGlobalSettingsRepository
    {
        public Task<List<tblGetGlobalSettingsDto>> GetGlobalSettings();
        public Task<MessageResponseModel> UpdateGlobalSettings(tblUpdateGlobalSettingsDto settingsDto);
        public Task<tblGetGlobalSettingsDto> GetGlobalValueBySettingKey(string settingKey);
    }
}
