//using AFP.DATA.DbContexts;
//using AFP.DATA.DbContexts.Models;
//using AFP.DTOs.NotificationDtos;
//using AFP.Fusion.User.Interface.INotificationRepository;

//namespace AFP.Fusion.User.REPOSITORY.NotificationServiceRepository
//{
//    public class UserGroupService : IUserGroupService
//    {
//        private readonly ALFGRPDB _dbContext; 
//        public UserGroupService(ALFGRPDB dbContext)
//        {
//            _dbContext = dbContext;
//        }

///*        public async Task<TblUserInfo> GetUserAsync(long userId)
//        {
//            return await _dbContext.TblUserInfo.FindAsync(userId);
//        }

//        public async Task<Group> GetGroupAsync(string groupId)
//        {
//            return await _dbContext.Groups.FindAsync(groupId);
//        }

//        public async Task AddUserToGroupAsync(string userId, string groupId)
//        {
//            var group = await GetGroupAsync(groupId);

//            if (group != null && !group.UserIds.Contains(userId))
//            {
//                group.UserIds.Add(userId);
//                await _dbContext.SaveChangesAsync();
//            }
//        }

//        public async Task RemoveUserFromGroupAsync(string userId, string groupId)
//        {
//            var group = await GetGroupAsync(groupId);

//            if (group != null && group.UserIds.Contains(userId))
//            {
//                group.UserIds.Remove(userId);
//                await _dbContext.SaveChangesAsync();
//            }
//        }*/
//    }
//}
