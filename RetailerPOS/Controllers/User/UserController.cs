using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.UserDtos.AuthDto;
using AFP.DTOS.DTOs.UserDtos.UserAttributDto;
using AFP.DTOS.DTOs.UserDtos.UserInfoDto;
using AFP.Fusion.User.Interface.IUserRepository;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace ALF_Fusion.Controllers.User
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private static IUserRepository _user = default!;
        public UserController(IUserRepository userRepository)
        {
            _user = userRepository;
        }

        /// <summary>
        /// Create New User
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateUser")]
        public async Task<IActionResult> CreateUser(tblCreateUserDto user)
        {
            try
            {
                var rusult = await _user.CreateUser(user);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get All User Information
        /// </summary>
        /// <param name="SUBId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetAllUserInfo")]
        public async Task<IActionResult> GetAllUserInfo(long? SUBId, string? natureOfEmploymentId)//,string? viewOrder, long pageSize, long pageNumber)
        {
            try
            {
                // Parse the comma-separated string into a List<long>
                List<long>? natureOfEmploymentIdList = string.IsNullOrWhiteSpace(natureOfEmploymentId)
                    ? null
                    : natureOfEmploymentId.Split(',').Select(long.Parse).ToList();

                var rusult = await _user.GetAllUserInfo(SUBId, natureOfEmploymentIdList);//, viewOrder, pageSize, pageNumber);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update User Informetion
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateUser")]
        public async Task<IActionResult> UpdateUser(tblUserInfoDto user)
        {
            try
            {
                var rusult = await _user.UpdateUser(user);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete User
        /// </summary>
        /// <param name="userDelete"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteUser")]
        public async Task<IActionResult> DeleteUser(tblUserStatusUpdateDto userDelete)
        {
            try
            {
                var rusult = await _user.DeleteUser(userDelete);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// User Status
        /// </summary>
        /// <param name="userStatus"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UserStatus")]
        public async Task<IActionResult> UserStatus(tblUserStatusUpdateDto userStatus)
        {
            try
            {
                var rusult = await _user.UserStatus(userStatus);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// User Unlock
        /// </summary>
        /// <param name="userUnlock"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UserUnlock")]
        public async Task<IActionResult> UserUnlock(SoftDeleteModel userUnlock)
        {
            try
            {
                var rusult = await _user.UserUnlock(userUnlock);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Reset User Password
        /// </summary>
        /// <param name="resetUser"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ResetUserPassword")]
        public async Task<IActionResult> ResetUserPassword(tblPasswordResetDto resetUser)
        {
            try
            {
                var rusult = await _user.ResetUserPassword(resetUser);

                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get User Info By Id
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetUserInfoById")]
        public async Task<IActionResult> GetUserInfoById([Required] long userId)
        {
            try
            {
                var rusult = await _user.GetUserInfoById(userId);

                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create Nature Of Employment
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateNatureOfEmployment")]
        public async Task<IActionResult> CreateNatureOfEmployment(tblOrganizationalUnitDto noe)
        {
            try
            {
                var rusult = await _user.CreateNatureOfEmployment(noe);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update Nature Of Employment
        /// </summary>
        /// <param name="noe"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateNatureOfEmployment")]
        public async Task<IActionResult> UpdateNatureOfEmployment(tblOrganizationalUnitDto noe)
        {
            try
            {
                var rusult = await _user.UpdateNatureOfEmployment(noe);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete Nature Of Employment
        /// </summary>
        /// <param name="noe"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteNatureOfEmployment")]
        public async Task<IActionResult> DeleteNatureOfEmployment(tblOrganizationalUnitDto noe)
        {
            try
            {
                var rusult = await _user.DeleteNatureOfEmployment(noe);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create Business Unit
        /// </summary>
        /// <param name="bu"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateBusinessUnit")]
        public async Task<IActionResult> CreateBusinessUnit(tblOrganizationalUnitDto bu)
        {
            try
            {
                var rusult = await _user.CreateBusinessUnit(bu);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update Business Unit
        /// </summary>
        /// <param name="bu"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateBusinessUnit")]
        public async Task<IActionResult> UpdateBusinessUnit(tblOrganizationalUnitDto bu)
        {
            try
            {
                var rusult = await _user.UpdateBusinessUnit(bu);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete Business Unit
        /// </summary>
        /// <param name="bu"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteBusinessUnit")]
        public async Task<IActionResult> DeleteBusinessUnit(tblOrganizationalUnitDto bu)
        {
            try
            {
                var rusult = await _user.DeleteBusinessUnit(bu);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create Division
        /// </summary>
        /// <param name="division"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateDivision")]
        public async Task<IActionResult> CreateDivision(tblOrganizationalUnitDto division)
        {
            try
            {
                var rusult = await _user.CreateDivision(division);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update Division
        /// </summary>
        /// <param name="division"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateDivision")]
        public async Task<IActionResult> UpdateDivision(tblOrganizationalUnitDto division)
        {
            try
            {
                var rusult = await _user.UpdateDivision(division);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete Division
        /// </summary>
        /// <param name="division"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteDivision")]
        public async Task<IActionResult> DeleteDivision(tblOrganizationalUnitDto division)
        {
            try
            {
                var rusult = await _user.DeleteDivision(division);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create Department
        /// </summary>
        /// <param name="dept"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateDepartment")]
        public async Task<IActionResult> CreateDepartment(tblOrganizationalUnitDto dept)
        {
            try
            {
                var rusult = await _user.CreateDepartment(dept);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update Department
        /// </summary>
        /// <param name="dept"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateDepartment")]
        public async Task<IActionResult> UpdateDepartment(tblOrganizationalUnitDto dept)
        {
            try
            {
                var rusult = await _user.UpdateDepartment(dept);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete Department
        /// </summary>
        /// <param name="dept"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteDepartment")]
        public async Task<IActionResult> DeleteDepartment(tblOrganizationalUnitDto dept)
        {
            try
            {
                var rusult = await _user.DeleteDepartment(dept);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create position
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreatePosition")]
        public async Task<IActionResult> CreatePosition(tblOrganizationalUnitDto position)
        {
            try
            {
                var rusult = await _user.CreatePosition(position);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update Position
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdatePosition")]
        public async Task<IActionResult> UpdatePosition(tblOrganizationalUnitDto position)
        {
            try
            {
                var rusult = await _user.UpdatePosition(position);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete Position
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeletePosition")]
        public async Task<IActionResult> DeletePosition(tblOrganizationalUnitDto position)
        {
            try
            {
                var rusult = await _user.DeletePosition(position);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create Designation
        /// </summary>
        /// <param name="designation"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateDesignation")]
        public async Task<IActionResult> CreateDesignation(tblOrganizationalUnitDto designation)
        {
            try
            {
                var rusult = await _user.CreateDesignation(designation);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update Designation
        /// </summary>
        /// <param name="designation"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateDesignation")]
        public async Task<IActionResult> UpdateDesignation(tblOrganizationalUnitDto designation)
        {
            try
            {
                var rusult = await _user.UpdateDesignation(designation);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete Designation
        /// </summary>
        /// <param name="designation"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteDesignation")]
        public async Task<IActionResult> DeleteDesignation(tblOrganizationalUnitDto designation)
        {
            try
            {
                var rusult = await _user.DeleteDesignation(designation);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create Section
        /// </summary>
        /// <param name="section"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateSection")]
        public async Task<IActionResult> CreateSection(tblOrganizationalUnitDto section)
        {
            try
            {
                var rusult = await _user.CreateSection(section);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update Section
        /// </summary>
        /// <param name="section"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateSection")]
        public async Task<IActionResult> UpdateSection(tblOrganizationalUnitDto section)
        {
            try
            {
                var rusult = await _user.UpdateSection(section);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete Section
        /// </summary>
        /// <param name="section"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteSection")]
        public async Task<IActionResult> DeleteSection(tblOrganizationalUnitDto section)
        {
            try
            {
                var rusult = await _user.DeleteSection(section);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create Subsection
        /// </summary>
        /// <param name="subsection"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateSubsection")]
        public async Task<IActionResult> CreateSubsection(tblOrganizationalUnitDto subsection)
        {
            try
            {
                var rusult = await _user.CreateSubsection(subsection);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update Subsection
        /// </summary>
        /// <param name="subsection"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateSubsection")]
        public async Task<IActionResult> UpdateSubsection(tblOrganizationalUnitDto subsection)
        {
            try
            {
                var rusult = await _user.UpdateSubsection(subsection);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete Subsection
        /// </summary>
        /// <param name="subsection"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteSubsection")]
        public async Task<IActionResult> DeleteSubsection(tblOrganizationalUnitDto subsection)
        {
            try
            {
                var rusult = await _user.DeleteSubsection(subsection);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        //[HttpPost]
        //[Route("FileUploader")]
        //public async Task<IActionResult> FileUploader(tblFileUploaderDto fileInfo)
        //{
        //    try
        //    {
        //        var rusult = await _user.FileUploader(fileInfo);
        //        return Ok(rusult);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}
    }
}
