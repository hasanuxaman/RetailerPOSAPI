using AFP.DTOS.DTOs.UserDtos.AuthDto;
using AFP.Fusion.User.Interface.IUserRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ALF_Fusion.Controllers.User
{

    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private static IAuthRepository _Iauth = default!;

        public AuthController(IAuthRepository authRepository)
        {
            _Iauth = authRepository;
        }

        /// <summary>
        /// Login Api Open for all
        /// </summary>
        /// <param name="credentials"></param>
        /// <returns></returns>
        /// 

        [AllowAnonymous]
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] UserCredentialsDto credentials)
        {
            try
            {
               
                string ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

                var rusult = await _Iauth.Login(credentials, ipAddress);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get User Information By Token
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetUser")]
        public async Task<IActionResult> GetUser()
        {
            try
            {
                var userId = Convert.ToInt64(User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value);
                var rusult = await _Iauth.GetUser(userId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Change User Password
        /// </summary>
        /// <param name="changePasswordDto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ChangePassword")]
        public async Task<IActionResult> ChangePassword(tblChangePasswordDto changePasswordDto)
        {
            try
            {               
                var rusult = await _Iauth.ChangePassword(changePasswordDto);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("Logout")]
        public async Task<IActionResult> Logout(long userId, string? deviceId)
        {
            try
            {
                var rusult = await _Iauth.Logout(userId,  deviceId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
