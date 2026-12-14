using AFP.Repository.IRepository.IUserLogRepository;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Log
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserLogController : ControllerBase
    {
        private readonly IUserLogService _userLogService;
        public UserLogController(IUserLogService userLogService)
        {
            _userLogService = userLogService;
        }


        [HttpGet]
        [Route("GetUserLogs")]
        public async Task<IActionResult> GetUserLogs(long userId)
        {
            try
            {
                var rusult = await _userLogService.GetUserLogs(userId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}

