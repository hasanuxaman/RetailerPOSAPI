using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.UserDtos.GlobalSettingsDto;
using AFP.Fusion.User.Interface.IUserRepository;
using Microsoft.EntityFrameworkCore;

namespace AFP.Fusion.User.REPOSITORY.UserRepository
{
    public class GlobalSettingsRepository : IGlobalSettingsRepository
    {
        private ALFGRPDB _dbContext;
        public GlobalSettingsRepository(ALFGRPDB dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<tblGetGlobalSettingsDto>> GetGlobalSettings()
        {
            try
            {
                var result = await (from gs in _dbContext.TblGlobalSettings
                                    where gs.IsActive == true
                                    select new tblGetGlobalSettingsDto
                                    {
                                        Id = gs.IntId,
                                        SettingKey = gs.StrSettingkey,
                                        SettingValue = gs.StrSettingValue.Trim(),
                                        DataType = gs.StrDataType,
                                        Description = gs.StrDescription
                                    }).ToListAsync();

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<MessageResponseModel> UpdateGlobalSettings(tblUpdateGlobalSettingsDto settingsDto)
        {
            var msg = new MessageResponseModel();

            try
            {
                var setting = await _dbContext.TblGlobalSettings
                    .FirstOrDefaultAsync(s => s.StrSettingkey == settingsDto.Settingkey && s.IsActive == true);

                if (setting == null)
                {
                    msg.success = false;
                    msg.statuscode = 404;
                    msg.message = "Setting not found or inactive.";
                    return msg;
                }
                var allowedDataTypes = new List<string> { "json", "boolean", "float", "integer", "string" };
                if (!allowedDataTypes.Contains(settingsDto.DataType.ToLower()))
                {
                    msg.success = false;
                    msg.statuscode = 400;
                    msg.message = "Invalid DataType. Accepted values are: json, boolean, float, integer, string.";
                    return msg;
                }
                setting.StrSettingValue = settingsDto.SettingValue.ToString(); 
                setting.StrDataType = settingsDto.DataType;
                setting.IntUpdatedBy = settingsDto.UpdatedBy;
                setting.DteUpdatedDate = DateTime.Now;

                _dbContext.TblGlobalSettings.Update(setting);
                await _dbContext.SaveChangesAsync();

                msg.success = true;
                msg.statuscode = 200;
                msg.message = "Setting updated successfully.";
                return msg;
            }
            catch (Exception ex)
            {
                msg.success = false;
                msg.statuscode = 500;
                msg.message = $"An error occurred while updating the setting: {ex.Message}";
                return msg;
            }
        }
        public async Task<MessageResponseModel> AddGlobalSettings(tblAddGlobalSettingsDto settingsDto)
        {
            var msg = new MessageResponseModel();

            try
            {
                var setting = await _dbContext.TblGlobalSettings
                    .FirstOrDefaultAsync(s => s.StrSettingkey == settingsDto.SettingKey && s.IsActive == true);

                if (setting != null)
                {
                    msg.success = false;
                    msg.statuscode = 400;
                    msg.message = "Setting already exists.";
                    return msg;
                }
                var allowedDataTypes = new List<string> { "json", "boolean", "float", "integer", "string" };
                if (!allowedDataTypes.Contains(settingsDto.DataType.ToLower()))
                {
                    msg.success = false;
                    msg.statuscode = 400;
                    msg.message = "Invalid DataType. Accepted values are: json, boolean, float, integer, string.";
                    return msg;
                }
                var newSetting = new TblGlobalSettings
                {
                    StrSettingkey = settingsDto.SettingKey,
                    StrSettingValue = settingsDto.SettingValue.ToString(),
                    StrDataType = settingsDto.DataType,
                    StrDescription = settingsDto.Description,
                    IsActive = true,
                    IntCreatedBy = settingsDto.UpdatedBy,
                    DteCreatedDate = DateTime.Now
                };

                _dbContext.TblGlobalSettings.Add(newSetting);
                await _dbContext.SaveChangesAsync();

                msg.success = true;
                msg.statuscode = 200;
                msg.message = "Setting added successfully.";
                return msg;
            }
            catch (Exception ex)
            {
                msg.success = false;
                msg.statuscode = 500;
                msg.message = $"An error occurred while adding the setting: {ex.Message}";
                return msg;
            }
        }
        public async Task<tblGetGlobalSettingsDto> GetGlobalValueBySettingKey(string settingKey)
        {
            try
            {
                var result = await (from gs in _dbContext.TblGlobalSettings
                                    where gs.StrSettingkey.Replace(" ", "").Trim().ToLower() == settingKey.Replace(" ", "").Trim().ToLower() && gs.IsActive == true
                                    select new tblGetGlobalSettingsDto
                                    {
                                        //Id = gs.IntId,
                                        //SettingKey = gs.StrSettingkey,
                                        SettingValue = gs.StrSettingValue,
                                        DataType = gs.StrDataType,
                                        Description = gs.StrDescription
                                    }).FirstOrDefaultAsync();

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
