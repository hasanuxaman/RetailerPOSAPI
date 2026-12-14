using AFP.DATA.DbContexts;
using Microsoft.EntityFrameworkCore;
using AFP.DATA.DbContexts.Models;

public class MonthlyJobService : BackgroundService
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<MonthlyJobService> _logger;
    private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(1); 

    public MonthlyJobService(IServiceScopeFactory serviceScopeFactory, ILogger<MonthlyJobService> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.Now;

            // Check if it is the last day of the month at 11:30 pm
            if (now.Day == DateTime.DaysInMonth(now.Year, now.Month) && now.Hour == 23 && now.Minute == 30)
            {
                await RunJobAsync();
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken); 
            }

            await Task.Delay(_checkInterval, stoppingToken);
        }
    }

    private async Task RunJobAsync()
    {
        using (var scope = _serviceScopeFactory.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<ALFGRPDB>();

            try
            {
                // Execute the stored procedure
                await dbContext.Database.ExecuteSqlRawAsync("EXEC [rnd].[UpdateWriterTransactionSummary]");

                // Log success
                await dbContext.TblJobExecutionLog.AddAsync(new TblJobExecutionLog
                {
                    StrJobName = "UpdateWriterTransactionSummary",
                    DteExecutionTime = DateTime.Now,
                    StrStatus = "Success"
                });

                _logger.LogInformation("Monthly job executed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing monthly job.");

                // Log failure
                await dbContext.TblJobExecutionLog.AddAsync(new TblJobExecutionLog
                {
                    StrJobName = "UpdateWriterTransactionSummary",
                    DteExecutionTime = DateTime.Now,
                    StrStatus = "Failure",
                    StrErrorMessage = ex.Message
                });
            }

            await dbContext.SaveChangesAsync();
        }
    }
}
