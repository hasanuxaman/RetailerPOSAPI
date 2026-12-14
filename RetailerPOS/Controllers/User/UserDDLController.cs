using AFP.Fusion.User.Interface.IUserRepository;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ALF_Fusion.Controllers.User
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserDDLController : ControllerBase
    {
        private static IUserRepositoryDDL _userDDL = default!;
        public UserDDLController(IUserRepositoryDDL userRepositoryDDL)
        {
            _userDDL = userRepositoryDDL;
        }

        /// <summary>
        /// Get all User Dropdown List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetUserDDL")]
        public async Task<IActionResult> GetUserDDL()
        {
            try
            {
                var rusult = await _userDDL.GetUserDDL();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Nature Of Employment Dropdown List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetNatureOfEmploymentDDL")]
        public async Task<IActionResult> GetNatureOfEmploymentDDL()
        {
            try
            {
                var rusult = await _userDDL.GetNatureOfEmploymentDDL();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// User All Position Dropdown List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetUserPositionDDL")]
        public async Task<IActionResult> GetUserPositionDDL()
        {
            try
            {
                var rusult = await _userDDL.GetUserPositionDDL();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// All BusinessUnit Dropdown List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBusinessUnitDDL")]
        public async Task<IActionResult> GetBusinessUnitDDL(long? sbuTypeId)
        {
            try
            {
                var rusult = await _userDDL.GetBusinessUnitDDL(sbuTypeId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// All Division Dropdown List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetDivisionDDL")]
        public async Task<IActionResult> GetDivisionDDL()
        {
            try
            {
                var rusult = await _userDDL.GetDivisionDDL();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// All Department Dropdown List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetDepartmentDDL")]
        public async Task<IActionResult> GetDepartmentDDL()
        {
            try
            {
                var rusult = await _userDDL.GetDepartmentDDL();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// All Designation Dropdown List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetDesignationDDL")]
        public async Task<IActionResult> GetDesignationDDL()
        {
            try
            {
                var rusult = await _userDDL.GetDesignationDDL();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// All Section Dropdown List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetSectionDDL")]
        public async Task<IActionResult> GetSectionDDL()
        {
            try
            {
                var rusult = await _userDDL.GetSectionDDL();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// All SubSection Dropdown List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetSubSectionDDL")]
        public async Task<IActionResult> GetSubSectionDDL()
        {
            try
            {
                var rusult = await _userDDL.GetSubSectionDDL();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// All ReportingTo Dropdown List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetReportingToDDL")]
        public async Task<IActionResult> GetReportingToDDL()
        {
            try
            {
                var rusult = await _userDDL.GetReportingToDDL();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Project All Module Dropdown List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetNavigationModuleDDL")]
        public async Task<IActionResult> GetNavigationModuleDDL()
        {
            try
            {
                var rusult = await _userDDL.GetNavigationModuleDDL();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Project All Navigation Module Collapse Dropdown List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetNavigationCollapseMenuDDL")]
        public async Task<IActionResult> GetNavigationCollapseMenuDDL(long moduleId)
        {
            try
            {
                var rusult = await _userDDL.GetNavigationCollapseMenuDDL(moduleId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        ///  Get Role Dropdown List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetRoleDDL")]
        public async Task<IActionResult> GetRoleDDL()
        {
            try
            {
                var rusult = await _userDDL.GetRoleDDL();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get User Group Dropdown List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetUserGroupDDL")]
        public async Task<IActionResult> GetUserGroupDDL(string? groupType)
        {
            try
            {
                var rusult = await _userDDL.GetUserGroupDDL(groupType);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetApprovalFlowStatusDDL")]
        public async Task<IActionResult> GetApprovalFlowStatusDDL()
        {
            try
            {
                var rusult = await _userDDL.GetApprovalFlowStatusDDL();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetApprovalFlowDDL")]
        public async Task<IActionResult> GetApprovalFlowDDL()
        {
            try
            {
                var rusult = await _userDDL.GetApprovalFlowDDL();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpGet]
        [Route("GetUserBankInfo")]
        public async Task<IActionResult> GetUserBankInfo([Required] long userId)
        {
            try
            {
                var rusult = await _userDDL.GetUserBankInfo(userId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetUserBankAccountNoById")]
        public async Task<IActionResult> GetUserBankAccountNoById([Required]long bankId, [Required] long userId)
        {
            try
            {
                var rusult = await _userDDL.GetUserBankAccountNoById(bankId, userId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetSystemRoleNameDDL")]
        public async Task<IActionResult> GetSystemRoleNameDDL()
        {
            try
            {
                var rusult = await _userDDL.GetSystemRoleNameDDL();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
