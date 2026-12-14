using AFP.DTOS.DTOs.UserDtos.GlobalSettingsDto;
using AFP.Fusion.User.Interface.IUserRepository;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.User
{
    [Route("api/[controller]")]
    [ApiController]
    public class GlobalSettingsController : ControllerBase
    {
        private static IGlobalSettingsRepository _globalSettings = default!;
        public GlobalSettingsController(IGlobalSettingsRepository globalSettingsRepository)
        {
            _globalSettings = globalSettingsRepository;
        }

        [HttpGet]
        [Route("GetGlobalSettings")]
        public async Task<IActionResult> GetGlobalSettings()
        {
            try
            {
                var rusult = await _globalSettings.GetGlobalSettings();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("UpdateGlobalSettings")]
        public async Task<IActionResult> UpdateGlobalSettings(tblUpdateGlobalSettingsDto settingsDto)
        {
            try
            {
                var rusult = await _globalSettings.UpdateGlobalSettings(settingsDto);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetGlobalValueBySettingKey")]
        public async Task<IActionResult> GetGlobalValueBySettingKey(string settingKey)
        {
            try
            {
                var rusult = await _globalSettings.GetGlobalValueBySettingKey(settingKey);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
