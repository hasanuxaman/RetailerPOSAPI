using AFP.DATA.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace ALF_Fusion.Job_Scheduler
{
    public class JobScheduler : IHostedService, IDisposable
    {
        private Timer _timer;
        private readonly ILogger<JobScheduler> _logger;
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public JobScheduler(ILogger<JobScheduler> logger, IServiceScopeFactory serviceScopeFactory)
        {
            _logger = logger;
            _serviceScopeFactory = serviceScopeFactory;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Job Scheduler started.");

            // Set the initial delay and interval for the job
            var initialDelay = TimeSpan.FromMinutes(2); // Change this to your desired initial delay
            var interval = TimeSpan.FromMinutes(2); // Change this to your desired interval

            _timer = new Timer(TruncateUserTokenTable, null, initialDelay, interval);

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Job Scheduler stopped.");
            _timer?.Change(Timeout.Infinite, 0);

            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }

        private async void TruncateUserTokenTable(object state)
        {
            using (var scope = _serviceScopeFactory.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ALFGRPDB>();

                try
                {
                    // Truncate the tblUserToken table
                    await dbContext.Database.ExecuteSqlRawAsync("TRUNCATE TABLE tblUserToken");
                    _logger.LogInformation($"tblUserToken table truncated at {DateTime.Now}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while truncating");
                }
            }
        }
    }
}
