using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using Microsoft.EntityFrameworkCore;

namespace ALF_Fusion.Middlewares
{
    public class ApiHitLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ApiHitLoggingMiddleware> _logger;

        public ApiHitLoggingMiddleware(RequestDelegate next, ILogger<ApiHitLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, ALFGRPDB _dbContext)
        {
            var strPath = context.Request.Path.ToString();

            // Log the API hit
            _logger.LogInformation($"API Hit: {strPath}");

            // Update the database with the hit count
            var apiHit = await _dbContext.TblApiHit.Where(a=>a.StrPath == strPath).FirstOrDefaultAsync();
            if (apiHit == null)
            {
                apiHit = new TblApiHit { StrPath = strPath, IntHitCount = 1 };
                _dbContext.TblApiHit.Add(apiHit);
            }
            else
            {
                apiHit.IntHitCount++;
                _dbContext.TblApiHit.Update(apiHit);
            }

            await _dbContext.SaveChangesAsync();
            await _next(context);
        }
    }
}
