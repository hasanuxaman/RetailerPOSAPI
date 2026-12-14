//using AFP.DATA.DbContexts;
//using AFP.Fusion.User.REPOSITORY.NotificationServiceRepository;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Caching.Memory;
//using Microsoft.Extensions.Logging;
//using Microsoft.Extensions.Hosting;
//using System;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;

//namespace AFP.Fusion.User.REPOSITORY.NotificationServiceRepository
//{
//    public class UserGroupsChangeTracker : IHostedService
//    {
//        private readonly IServiceScopeFactory _scopeFactory;
//        private readonly IMemoryCache _cache;
//        private readonly ILogger<UserGroupsChangeTracker> _logger;
//        private Task _executingTask;
//        private CancellationTokenSource _stoppingCts;

//        public UserGroupsChangeTracker(IServiceScopeFactory scopeFactory, IMemoryCache cache, ILogger<UserGroupsChangeTracker> logger)
//        {
//            _scopeFactory = scopeFactory;
//            _cache = cache;
//            _logger = logger;
//        }

//        public Task StartAsync(CancellationToken cancellationToken)
//        {
//            _logger.LogInformation("UserGroupsChangeTracker is starting.");
//            _stoppingCts = new CancellationTokenSource();
//            _executingTask = TrackChangesAsync(_stoppingCts.Token);
//            return _executingTask.IsCompleted ? _executingTask : Task.CompletedTask;
//        }

//        public async Task StopAsync(CancellationToken cancellationToken)
//        {
//            if (_executingTask == null)
//            {
//                return;
//            }

//            _logger.LogInformation("UserGroupsChangeTracker is stopping.");
//            _stoppingCts.Cancel();
//            await Task.WhenAny(_executingTask, Task.Delay(-1, cancellationToken));
//            cancellationToken.ThrowIfCancellationRequested();
//        }

//        private async Task TrackChangesAsync(CancellationToken stoppingToken)
//        {
//            var lastUpdateTime = DateTime.Now.AddMinutes(-35); // Initial offset
//            while (!stoppingToken.IsCancellationRequested)
//            {
//                try
//                {
//                    using (var scope = _scopeFactory.CreateScope())
//                    {
//                        var dbContext = scope.ServiceProvider.GetRequiredService<ALFGRPDB>();

//                        var changedGroups = await dbContext.TblUserGroupRow
//                            .Where(ug => ug.DteUpdatedDate > lastUpdateTime)
//                            .AsNoTracking()
//                            .GroupBy(ug => ug.IntUserId)
//                            .Select(g => new
//                            {
//                                UserId = g.Key.ToString(),
//                                Groups = g.Select(ug => ug.IntUserGroupHeaderId.ToString()).ToList()
//                            })
//                            .ToListAsync(stoppingToken);

//                        foreach (var userGroup in changedGroups)
//                        {
//                            var groupSet = new HashSet<string>(userGroup.Groups);
//                            _cache.Set($"UserGroups_{userGroup.UserId}", groupSet, TimeSpan.FromHours(1));
//                            //NotificationHub.UpdateUserGroup(userGroup.UserId, groupSet);
//                        }

//                        _logger.LogInformation("Incremental update completed. Users updated: {UserCount}", changedGroups.Count);
//                        lastUpdateTime = DateTime.Now;
//                    }

//                    await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError(ex, "Error during incremental update");
//                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
//                }
//            }
//        }
//    }
//}