using AFP.DTOS.DTOs.UserDtos.AclDto;
using AFP.DTOS.DTOs.UserDtos.MenuDto;
using AFP.Fusion.User.Interface.IUserRepository;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.User
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserMenuController : Controller
    {
        private static IUserMenuRepository _IuserMenu = default!;

        public UserMenuController(IUserMenuRepository userMenuRepository)
        {
            _IuserMenu = userMenuRepository;
        }
        /// <summary>
        /// User wise Menu List
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetUserMenu")]
        public async Task<IActionResult> GetUserMenu(long uid)
        {
            try
            {
                var rusult = await _IuserMenu.GetUserMenu(uid);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create Navigation Module
        /// </summary>
        /// <param name="module"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateModule")]
        public async Task<IActionResult> CreateModule(tblCreateNavigationModuleDto module)
        {
            try
            {
                var rusult = await _IuserMenu.CreateModule(module);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create Navigation Collapse Menu or Child Item 
        /// </summary>
        /// <param name="module"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateMenu")]
        public async Task<IActionResult> CreateMenu(tblCreateNavigationDto navigation)
        {
            try
            {
                var rusult = await _IuserMenu.CreateMenu(navigation);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get User Menu List 
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetUserMenuList")]
        public async Task<IActionResult> GetUserMenuList(long userId)
        {
            try
            {
                var rusult = await _IuserMenu.GetUserMenuList(userId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update User Menu List
        /// </summary>
        /// <param name="userMenu"></param>
        /// <returns></returns>

        [HttpPost]
        [Route("UpdateUserMenu")]
        public async Task<IActionResult> UpdateUserMenuList(tblMenuGroupHeaderDto userMenu)
        {
            try
            {
                var rusult = await _IuserMenu.UpdateUserMenuList(userMenu);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Role wise Menu List by RoleId
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetRoleMenuList")]
        public async Task<IActionResult> GetRoleMenuList(long roleId)
        {
            try
            {
                var rusult = await _IuserMenu.GetRoleMenuList(roleId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        [Route("UpdateRoleMenu")]
        public async Task<IActionResult> UpdateRoleMenuList(tblMenuGroupHeaderDto roleMenu)
        {
            try
            {
                var rusult = await _IuserMenu.UpdateRoleMenuList(roleMenu);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
        /// <summary>
        /// Group wise Menu List by GroupId
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetGroupMenuList")]
        public async Task<IActionResult> GetGroupMenuList(long groupId)
        {
            try
            {
                var rusult = await _IuserMenu.GetGroupMenuList(groupId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update Group Of User Menu
        /// </summary>
        /// <param name="groupMenu"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateGroupOfUserMenu")]
        public async Task<IActionResult> UpdateGroupOfUserMenu(tblMenuGroupHeaderDto groupMenu)
        {
            try
            {
                var rusult = await _IuserMenu.UpdateGroupOfUserMenu(groupMenu);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Create User Group
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>

        [HttpPost]
        [Route("CreateGroup")]
        public async Task<IActionResult> CreateGroup(tblAllGroupOfUserDto group)
        {
            try
            {
                var rusult = await _IuserMenu.CreateGroup(group);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Update User Group
        /// </summary>
        /// <param name="updateGroup"></param>
        /// <returns></returns>

        [HttpPost]
        [Route("UpdateGroup")]
        public async Task<IActionResult> UpdateGroup(tblGroupOfUserDto updateGroup)
        {
            try
            {
                var rusult = await _IuserMenu.UpdateGroup(updateGroup);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Delete User Group
        /// </summary>
        /// <param name="deleteGroup"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteGroup")]
        public async Task<IActionResult> DeleteGroup(tblGroupOfUserDto deleteGroup)
        {
            try
            {
                var rusult = await _IuserMenu.DeleteGroup(deleteGroup);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Get Group Of User
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetGroupOfUser")]
        public async Task<IActionResult> GetGroupOfUser(long? groupId, string? groupType)
        {
            try
            {
                var rusult = await _IuserMenu.GetGroupOfUser(groupId, groupType);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Add Group Of User
        /// </summary>
        /// <param name="groupOfUser"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AddGroupOfUser")]
        public async Task<IActionResult> AddGroupOfUser(tblAllGroupOfUserDto groupOfUser)
        {
            try
            {
                var rusult = await _IuserMenu.AddGroupOfUser(groupOfUser);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        ///  Delete Group Of User
        /// </summary>
        /// <param name="deleteGroupOfUser"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("DeleteGroupOfUser")]
        public async Task<IActionResult> DeleteGroupOfUser(tblAllGroupOfUserDto deleteGroupOfUser)
        {
            try
            {
                var rusult = await _IuserMenu.DeleteGroupOfUser(deleteGroupOfUser);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("CreateRole")]
        public async Task<IActionResult> CreateRole(tblRoleDto role)
        {
            try
            {
                var rusult = await _IuserMenu.CreateRole(role);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("UpdateRole")]
        public async Task<IActionResult> UpdateRole(tblRoleDto role)
        {
            try
            {
                var rusult = await _IuserMenu.UpdateRole(role);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("DeleteRole")]
        public async Task<IActionResult> DeleteRole(tblRoleDto role)
        {
            try
            {
                var rusult = await _IuserMenu.DeleteRole(role);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetRole")]
        public async Task<IActionResult> GetRole(long? roleId)
        {
            try
            {
                var rusult = await _IuserMenu.GetRole(roleId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("AddMenuShortcut")]
        public async Task<IActionResult> AddMenuShortcut(tblMenuShortcutDto menuShortcut)
        {
            try
            {
                var rusult = await _IuserMenu.AddMenuShortcut(menuShortcut);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("RemoveMenuShortcut")]
        public async Task<IActionResult> RemoveMenuShortcut(tblMenuShortcutDto menuShortcut)
        {
            try
            {
                var rusult = await _IuserMenu.RemoveMenuShortcut(menuShortcut);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetMenuShortcutList")]
        public async Task<IActionResult> GetMenuShortcutList(long userId)
        {
            try
            {
                var rusult = await _IuserMenu.GetMenuShortcutList(userId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetUsersPermissionByNavigationItemId")]
        public async Task<IActionResult> GetUsersPermissionByNavigationItemId(long navigationItemId)
        {
            try
            {
                var rusult = await _IuserMenu.GetUsersPermissionByNavigationItemId(navigationItemId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("AddSystemRolePermission")]
        public async Task<IActionResult> AddSystemRolePermission(tblAddSystemRolePermissionDto sysRolePermissio)
        {
            try
            {
                var rusult = await _IuserMenu.AddSystemRolePermission(sysRolePermissio);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpGet]
        [Route("GetSystemRolePermission")]
        public async Task<IActionResult> GetSystemRolePermission(long? sysRoleId)
        {
            try
            {
                var rusult = await _IuserMenu.GetSystemRolePermission(sysRoleId);
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Route("GetUserPermissionList")]
        public async Task<IActionResult> GetUserPermissionList()
        {
            try
            {
                var rusult = await _IuserMenu.GetUserPermissionList();
                return Ok(rusult);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
