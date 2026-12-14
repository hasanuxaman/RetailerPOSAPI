using AFP.DATA.DbContexts;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Concurrent;
using System.Security.Claims;

namespace AFP.Repository.IRepository.NotificationServiceRepository
{
    public class NotificationHub : Hub
    {
        private readonly ALFGRPDB _dbContext;
        private readonly IMemoryCache _cache;
        private static readonly ConcurrentDictionary<string, string> _userConnectionMap = new ConcurrentDictionary<string, string>();
        private static readonly ConcurrentDictionary<string, string> _connectionUserMap = new ConcurrentDictionary<string, string>();
        private static readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);
        public NotificationHub(ALFGRPDB dbContext, IMemoryCache cache)
        {
            _dbContext = dbContext;
            _cache = cache;
        }
        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                await base.OnConnectedAsync();
                return;
            }
            await _lock.WaitAsync();
            try
            {
                if (_userConnectionMap.TryGetValue(userId, out string existingConnectionId) && existingConnectionId != Context.ConnectionId)
                {
                    await RemoveUserFromGroups(existingConnectionId, userId);
                    _connectionUserMap.TryRemove(existingConnectionId, out _);
                    await DisconnectClient(existingConnectionId);
                }

                _userConnectionMap[userId] = Context.ConnectionId;
                _connectionUserMap[Context.ConnectionId] = userId;

                await AddUserToGroups(Context.ConnectionId, userId);
            }
            finally
            {
                _lock.Release();
            }

            await base.OnConnectedAsync();
        }
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var connectionId = Context.ConnectionId;
            await _lock.WaitAsync();
            try
            {
                if (_connectionUserMap.TryRemove(connectionId, out var userId))
                {
                    _userConnectionMap.TryRemove(userId, out string storedConnectionId);
                    if (storedConnectionId == connectionId)
                    {
                        await RemoveUserFromGroups(connectionId, userId);
                    }
                }
            }
            finally
            {
                _lock.Release();
            }
            Console.WriteLine($"User disconnected. ConnectionId: {connectionId}, Exception: {exception?.Message}");
            await base.OnDisconnectedAsync(exception);
        }
        private async Task AddUserToGroups(string connectionId, string userId)
        {
            await Groups.AddToGroupAsync(connectionId, $"user_{userId}");
            var userGroups = await GetUserGroupsFromCache(userId);
            foreach (var groupId in userGroups)
            {
                await Groups.AddToGroupAsync(connectionId, $"group_{groupId}");
            }
        }
        private async Task RemoveUserFromGroups(string connectionId, string userId)
        {
            var tasks = new List<Task>
            {
                Groups.RemoveFromGroupAsync(connectionId, $"user_{userId}")
            };
            var userGroups = await GetUserGroupsFromCache(userId);
            tasks.AddRange(userGroups.Select(groupId => Groups.RemoveFromGroupAsync(connectionId, $"group_{groupId}")));
            await Task.WhenAll(tasks);
        }
        private async Task DisconnectClient(string connectionId)
        {
            try
            {
                await Clients.Client(connectionId).SendAsync("ForceDisconnect", "New connection established from another location");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to disconnect client {connectionId}: {ex.Message}");
            }
        }
        private async Task<HashSet<string>> GetUserGroupsFromCache(string userId)
        {
            return await _cache.GetOrCreateAsync($"UserGroups_{userId}", async entry =>
            {
                entry.SlidingExpiration = TimeSpan.FromMinutes(30);
                entry.Size = 1;
                var groups = await _dbContext.TblUserGroupRow
                    .Where(ug => ug.IntUserId.ToString() == userId && ug.IsActive == true)
                    .Select(ug => ug.IntUserGroupHeaderId.ToString()).Distinct().AsNoTracking().ToListAsync();
                return new HashSet<string>(groups);
            });
        }
    }
}