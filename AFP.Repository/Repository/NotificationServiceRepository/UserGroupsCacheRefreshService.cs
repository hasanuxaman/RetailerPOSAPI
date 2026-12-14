//using AFP.DATA.DbContexts;
//using Microsoft.Extensions.Caching.Memory;
//using Microsoft.EntityFrameworkCore;
//using System.Collections.Concurrent;
//using AFP.Fusion.User.REPOSITORY.NotificationServiceRepository;

//namespace ALF_Fusion.Services
//{
//    public class UserGroupsCacheRefreshService : BackgroundService
//    {
//        private readonly IServiceProvider _serviceProvider;
//        private readonly IMemoryCache _cache;
//        private readonly ILogger<UserGroupsCacheRefreshService> _logger;
//        private readonly TimeSpan _refreshInterval = TimeSpan.FromMinutes(30);
//        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

//        public UserGroupsCacheRefreshService(
//            IServiceProvider serviceProvider,
//            IMemoryCache cache,
//            ILogger<UserGroupsCacheRefreshService> logger)
//        {
//            _serviceProvider = serviceProvider;
//            _cache = cache;
//            _logger = logger;
//        }

//        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//        {
//            while (!stoppingToken.IsCancellationRequested)
//            {
//                try
//                {
//                    await _semaphore.WaitAsync(stoppingToken);
//                    await RefreshCache(stoppingToken);
//                }
//                catch (OperationCanceledException)
//                {
//                    // Graceful shutdown
//                    _logger.LogInformation("UserGroupsCacheRefreshService is shutting down");
//                    break;
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError(ex, "An error occurred while refreshing the user groups cache");
//                }
//                finally
//                {
//                    _semaphore.Release();
//                }

//                await Task.Delay(_refreshInterval, stoppingToken);
//            }
//        }

//        private async Task RefreshCache(CancellationToken stoppingToken)
//        {
//            _logger.LogInformation("Starting user groups cache refresh");

//            using var scope = _serviceProvider.CreateScope();
//            var dbContext = scope.ServiceProvider.GetRequiredService<ALFGRPDB>();

//            var userGroups = await dbContext.TblUserGroupRow
//                .Where(ug => ug.IsActive==true)
//                .AsNoTracking()
//                .GroupBy(ug => ug.IntUserId)
//                .Select(g => new
//                {
//                    UserId = g.Key.ToString(),
//                    Groups = g.Select(ug => ug.IntUserGroupHeaderId.ToString()).ToList()
//                })
//                .ToListAsync(stoppingToken);

//            var refreshedGroups = new ConcurrentDictionary<string, HashSet<string>>();

//            Parallel.ForEach(userGroups, userGroup =>
//            {
//                var groupSet = new HashSet<string>(userGroup.Groups);
//                refreshedGroups[userGroup.UserId] = groupSet;
//                _cache.Set($"UserGroups_{userGroup.UserId}", groupSet, TimeSpan.FromHours(1));
//            });

//            //NotificationHub.UpdateUserGroups(refreshedGroups);
//            _logger.LogInformation("User groups cache refresh completed. Total users updated: {UserCount}", refreshedGroups.Count);
//        }
//    }
//}