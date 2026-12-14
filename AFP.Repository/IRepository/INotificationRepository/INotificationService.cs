using AFP.DTOS.DTOs.NotificationDtos;

namespace AFP.Repository.IRepository.INotificationRepository
{
    public interface INotificationService
    {
        Task SendNotificationToAllUsers(string message,long updatedBy);
        Task SendNotificationToUser(List<(long UserId, string Message)> notificationsList, long updatedBy);
        Task SendNotificationToGroup(long groupId, string message);
        Task<List<NotificationDto>> GetUserNotifications(long userId);
        Task MarkNotificationAsRead(long notificationId);
        Task MarkAllNotificationsAsReadForUser(long userId);
    }
}
