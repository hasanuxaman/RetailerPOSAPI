using AFP.DATA.DbContexts;
using AFP.DATA.DbContexts.Models;
using System.Security.Claims;

namespace ALF_Fusion.Middlewares
{
    public class UserActivityLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public UserActivityLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IServiceProvider serviceProvider)
        {

            if (HttpMethods.IsGet(context.Request.Method))
            {
                await _next(context);
                return;
            }

            var originalBodyStream = context.Response.Body;
            using (var responseBody = new MemoryStream())
            {
                context.Response.Body = responseBody;

                // Capture request data
                var request = await FormatRequest(context.Request);
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Anonymous";
                var userEmail = context.User.FindFirstValue(ClaimTypes.Name) ?? "Unknown";
                var path = context.Request.Path;
                var method = context.Request.Method;
                var timestamp = DateTime.Now;
                var ipAddress = context.Connection.RemoteIpAddress?.ToString();

                // Process the request
                await _next(context);

                // Capture response data
                var response = await FormatResponse(context.Response);

                // Log the activity
                using (var scope = serviceProvider.CreateScope())
                {
                    try
                    {
                        var dbContext = scope.ServiceProvider.GetRequiredService<ALFGRPDB>();
                        dbContext.TblUserActivityLogs.Add(new TblUserActivityLogs
                        {
                            StrUserId = userId,
                            StrUserEmail = userEmail,
                            StrPath = path,
                            StrMethod = method,
                            StrRequestBody = request,
                            StrResponseBody = response,
                            IntStatusCode = context.Response.StatusCode,
                            DteTimestamp = timestamp,
                            StrIpAddress = ipAddress
                        });
                        await dbContext.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        // Log the exception
                        Console.WriteLine($"Error saving user activity log: {ex.Message}");
                        Console.WriteLine($"StackTrace: {ex.StackTrace}");
                        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                        await context.Response.WriteAsync("An error occurred while logging user activity.");
                    }
                }

                await responseBody.CopyToAsync(originalBodyStream);
            }
        }

        private async Task<string> FormatRequest(HttpRequest request)
        {
            request.EnableBuffering();
            var body = await new StreamReader(request.Body).ReadToEndAsync();
            request.Body.Position = 0;
            return body;
        }

        private async Task<string> FormatResponse(HttpResponse response)
        {
            response.Body.Seek(0, SeekOrigin.Begin);
            var text = await new StreamReader(response.Body).ReadToEndAsync();
            response.Body.Seek(0, SeekOrigin.Begin);
            return text;
        }
    }
}