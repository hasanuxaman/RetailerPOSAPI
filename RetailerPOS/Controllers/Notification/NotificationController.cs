
using AFP.Repository.IRepository.INotificationRepository;
using Microsoft.AspNetCore.Mvc;

namespace ALF_Fusion.Controllers.Notification
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpPost]
        [Route("SendNotificationToAllUsers")]
        public async Task<IActionResult> SendNotificationToAllUsers([FromBody] string message, long updatedBy)
        {
            await _notificationService.SendNotificationToAllUsers(message, updatedBy);
            return Ok();
        }

        [HttpPost]
        [Route("SendNotificationToUser")]
        public async Task<IActionResult> SendNotificationToUser(List<(long UserId, string Message)> notificationsListe, long updatedBy)
        {

            await _notificationService.SendNotificationToUser(notificationsListe, updatedBy);
            return Ok();
        }

        [HttpPost]
        [Route("SendNotificationToGroup")]
        public async Task<IActionResult> SendNotificationToGroup(long groupId, [FromBody] string message)
        {
            await _notificationService.SendNotificationToGroup(groupId, message);
            return Ok();
        }

        [HttpGet]
        [Route("GetUserNotifications")]
        public async Task<IActionResult> GetUserNotifications(long userId)
        {
            var notifications = await _notificationService.GetUserNotifications(userId);
            return Ok(notifications);
        }

        [HttpPost]
        [Route("MarkAsRead")]
        public async Task<IActionResult> MarkAsRead(long notificationId)
        {
            await _notificationService.MarkNotificationAsRead(notificationId);
            return Ok();
        }

        [HttpPost]
        [Route("MarkAllAsRead")]
        public async Task<IActionResult> MarkAllAsRead(long userId)
        {
            await _notificationService.MarkAllNotificationsAsReadForUser(userId);
            return Ok();
        }
        /*
        private readonly INotificationService _notificationService;
        private readonly IUserGroupService _userGroupService;

        public NotificationController(INotificationService notificationService, IUserGroupService userGroupService)
        {
            _notificationService = notificationService;
            _userGroupService = userGroupService;
        }
         
        [HttpPost]
        [Route("user/{userId}")]
        public async Task<IActionResult> SendNotificationToUser(long userId, [FromBody] string message)
        {
            var user = await _userGroupService.GetUserAsync(userId);
            if (user == null)
                return NotFound("User not found");

            await _notificationService.SendNotificationToUser(userId, message);
            return Ok();
        }

        [HttpPost]
        [Route("group/{groupId}")]
        public async Task<IActionResult> SendNotificationToGroup(string groupId, [FromBody] string message)
        {
            var group = await _userGroupService.GetGroupAsync(groupId);
            if (group == null)
                return NotFound("Group not found");

            await _notificationService.SendNotificationToGroup(group.Name, message);
            return Ok();
        }

        [HttpPost]
        [Route("addToGroup")]
        public async Task<IActionResult> AddUserToGroup(string userId, string groupId)
        {
            await _userGroupService.AddUserToGroupAsync(userId, groupId);
            return Ok();
        }

        [HttpPost]
        [Route("removeFromGroup")]
        public async Task<IActionResult> RemoveUserFromGroup(string userId, string groupId)
        {
            await _userGroupService.RemoveUserFromGroupAsync(userId, groupId);
            return Ok();
        }
        [HttpPost]
        public async Task<IActionResult> SendNotification([FromBody] string message)
        {
            await _notificationService.SendNotificationToAll(message);
            return Ok();
        }*/
    }
}
