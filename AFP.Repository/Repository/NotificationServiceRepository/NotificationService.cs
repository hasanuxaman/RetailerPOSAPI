using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using AFP.DTOS.DTOs.NotificationDtos;
using AFP.Repository.IRepository.INotificationRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace AFP.Repository.IRepository.NotificationServiceRepository
{
    public class NotificationService : INotificationService
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ALFGRPDB _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public NotificationService(IHubContext<NotificationHub> hubContext, ALFGRPDB dbContext, IHttpContextAccessor httpContextAccessor)
        {
            _hubContext = hubContext;
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Send Notification To Al lUsers
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public async Task SendNotificationToAllUsers(string message, long updatedBy)
        {
            var notification = new TblNotifications
            {
                StrMessage = message,
                DteSentAt = DateTime.Now,
                IsRead = false,
                IntUpdatedBy = updatedBy,
                IntCreatedBy = updatedBy,
                DteUpdatedDate = DateTime.Now,
                DteCreatedDate = DateTime.Now,
                IsActive = true
            };

            _dbContext.TblNotifications.Add(notification);
            await _dbContext.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("ReceiveNotification", message);
        }

        /// <summary>
        /// Send Notification To Single User
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public async Task SendNotificationToUser(List<(long UserId, string Message)> notificationsList, long updatedBy)
        {
            if (notificationsList == null || !notificationsList.Any())
            {
                throw new ArgumentException("Notifications list cannot be null or empty.", nameof(notificationsList));
            }

            var notifications = notificationsList
                .Select(n => new TblNotifications
                {

                    StrMessage = n.Message,
                    DteSentAt = DateTime.Now,
                    IntSentToUserId = n.UserId,
                    IsRead = false,
                    IntUpdatedBy = updatedBy,
                    IntCreatedBy = updatedBy,
                    DteUpdatedDate = DateTime.Now,
                    DteCreatedDate = DateTime.Now,
                    IsActive = true
                }).ToList();

            await _dbContext.TblNotifications.AddRangeAsync(notifications);

            foreach (var notification in notificationsList)
            {
                await _hubContext.Clients.User(notification.UserId.ToString()).SendAsync("ReceiveNotification", notification.Message);
            }

            await _dbContext.SaveChangesAsync();

        }


        /// <summary>
        /// Send Notification To Group of User
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public async Task SendNotificationToGroup(long groupId, string message)
        {
            var groupUsers = await _dbContext.TblUserGroupRow
                .Where(ug => ug.IntUserGroupHeaderId == groupId)
                .Select(ug => ug.IntUserId)
                .ToListAsync();

            var notifications = groupUsers.Select(userId => new TblNotifications
            {
                StrMessage = message,
                DteSentAt = DateTime.Now,
                IntSentToUserId = userId,
                IntSentToGroupId = groupId,
                IsRead = false
            }).ToList();

            _dbContext.TblNotifications.AddRange(notifications);
            await _dbContext.SaveChangesAsync();

            await _hubContext.Clients.Group(groupId.ToString()).SendAsync("ReceiveNotification", message);
        }

        /// <summary>
        /// Unread Notifications For User
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<List<NotificationDto>> GetUserNotifications(long userId)
        {
            try
            {
                List<NotificationDto> res = new List<NotificationDto>();

                res = await (from n in _dbContext.TblNotifications
                             join u in _dbContext.TblUserInfo on n.IntCreatedBy equals u.IntUserId into userGroup
                             from u in userGroup.DefaultIfEmpty()
                             where n.IntSentToUserId == userId
                             orderby n.DteSentAt descending
                             select new NotificationDto
                             {
                                 NotificationId = n.IntNotificationId,
                                 Message = n.StrMessage,
                                 SentToUserId = n.IntSentToUserId,
                                 SentToGroupId = n.IntSentToGroupId,
                                 IsRead = n.IsRead,
                                 SentAt = n.DteSentAt,
                                 ReadAt = n.DteReadAt,
                                 SenderPhotoPath = u != null ? u.StrPhotoPath : ""
                             }).ToListAsync();
                return res;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Mark Notification As Read
        /// </summary>
        /// <param name="notificationId"></param>
        /// <returns></returns>
        public async Task MarkNotificationAsRead(long notificationId)
        {
            var notification = await _dbContext.TblNotifications.FindAsync(notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
                notification.DteReadAt = DateTime.Now;
                await _dbContext.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Mark All Notifications As Read For User
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task MarkAllNotificationsAsReadForUser(long userId)
        {
            var unreadNotifications = await _dbContext.TblNotifications
                .Where(n => n.IntSentToUserId == userId && !n.IsRead)
                .ToListAsync();

            foreach (var notification in unreadNotifications)
            {
                notification.IsRead = true;
                notification.DteReadAt = DateTime.Now;
            }

            await _dbContext.SaveChangesAsync();
        }
        //public Task<List<NotificationDto>> GetUserNotifications(long userId)
        //{
        //    throw new NotImplementedException();
        //}

        //public Task MarkAllNotificationsAsReadForUser(long userId)
        //{
        //    throw new NotImplementedException();
        //}

        //public Task MarkNotificationAsRead(long notificationId)
        //{
        //    throw new NotImplementedException();
        //}

        //public Task SendNotificationToAllUsers(string message, long updatedBy)
        //{
        //    throw new NotImplementedException();
        //}

        //public Task SendNotificationToGroup(long groupId, string message)
        //{
        //    throw new NotImplementedException();
        //}

        //public Task SendNotificationToUser(List<(long UserId, string Message)> notificationsList, long updatedBy)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
