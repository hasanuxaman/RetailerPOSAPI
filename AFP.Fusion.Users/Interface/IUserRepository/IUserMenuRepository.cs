using AFP.DTOS.DTOs.CommonDtos;
using AFP.DTOS.DTOs.UserDtos.AclDto;
using AFP.DTOS.DTOs.UserDtos.MenuDto;

namespace AFP.Fusion.User.Interface.IUserRepository
{
    public interface IUserMenuRepository
    {
        public Task<List<tblNavigationItemDto>> GetUserMenu(long uid);
        public Task<MessageResponseModel> CreateModule(tblCreateNavigationModuleDto module);
        public Task<MessageResponseModel> CreateMenu(tblCreateNavigationDto navigation);
        public Task<List<tblUserMenuListDto>> GetUserMenuList(long userId);
        public Task<MessageResponseModel> UpdateUserMenuList(tblMenuGroupHeaderDto userMenu);
        public Task<List<tblMenuListDto>> GetRoleMenuList(long roleId);
        public Task<MessageResponseModel> UpdateRoleMenuList(tblMenuGroupHeaderDto roleMenu);
        public Task<List<tblMenuListDto>> GetGroupMenuList(long groupId);
        public Task<MessageResponseModel> UpdateGroupOfUserMenu(tblMenuGroupHeaderDto groupMenu);
        public Task<MessageResponseModel> CreateGroup(tblAllGroupOfUserDto group);
        public Task<MessageResponseModel> UpdateGroup(tblGroupOfUserDto updateGroup);
        public Task<MessageResponseModel> DeleteGroup(tblGroupOfUserDto deleteGroup);
        public Task<List<tblAllGroupOfUserDto>> GetGroupOfUser(long? groupId , string? groupType);
        public Task<MessageResponseModel> AddGroupOfUser(tblAllGroupOfUserDto groupOfUser);
        public Task<MessageResponseModel> DeleteGroupOfUser(tblAllGroupOfUserDto deleteGroupOfUser);
        public Task<MessageResponseModel> CreateRole(tblRoleDto role);
        public Task<MessageResponseModel> UpdateRole(tblRoleDto role);
        public Task<MessageResponseModel> DeleteRole(tblRoleDto role);
        public Task<List<tblGetRoleDto>> GetRole(long? roleId);
        public Task<MessageResponseModel> AddMenuShortcut(tblMenuShortcutDto menuShortcut);
        public Task<MessageResponseModel> RemoveMenuShortcut(tblMenuShortcutDto menuShortcut);
        public Task<List<tblMenuShortcutDto>> GetMenuShortcutList(long userId);
        public Task<List<tblGetUsersWithPermissionByNavigationItemDto>> GetUsersPermissionByNavigationItemId(long navigationItemId);
        public Task<MessageResponseModel> AddSystemRolePermission(tblAddSystemRolePermissionDto sysRolePermissio);
        public Task<List<tblGetSystemRolePermissionDto>> GetSystemRolePermission(long? sysRoleId);
        public Task<List<tblTotalUserMenuListDto>> GetUserPermissionList();
    }
}
