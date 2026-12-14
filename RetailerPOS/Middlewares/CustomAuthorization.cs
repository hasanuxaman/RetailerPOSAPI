using AFP.DATA.DbContexts.Models;
using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Net;

namespace ALF_Fusion.Middleware
{
    public class CustomAuthorization
    {
        private readonly RequestDelegate _nextState;
        public CustomAuthorization(RequestDelegate nextSate)
        {
            _nextState = nextSate;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                var endPoint = httpContext.GetEndpoint();
                if (endPoint != null)
                {
                    var allowAnonymous = endPoint.Metadata.GetMetadata<AllowAnonymousAttribute>() != null;
                    var authorize = endPoint?.Metadata?.GetMetadata<AuthorizeAttribute>() != null;
                    if (allowAnonymous || (!allowAnonymous && !authorize))
                    {
                        await _nextState(httpContext);
                        return;
                    }

                    var token = httpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                    if (token == null)
                    {
                        await SendUnauthorizedResponse(httpContext, "Token Not Found");
                        return;
                    }

                    var handler = new JwtSecurityTokenHandler();
                    JwtSecurityToken jsonToken;
                    try
                    {
                        jsonToken = handler.ReadToken(token) as JwtSecurityToken;
                    }
                    catch
                    {
                        await SendUnauthorizedResponse(httpContext, "Invalid Token");
                        return;
                    }

                    if (jsonToken == null)
                    {
                        await SendUnauthorizedResponse(httpContext, "Invalid Token");
                        return;
                    }

                    DateTime expirationTime = jsonToken.ValidTo;
                    if (expirationTime < DateTime.Now)
                    {
                        await SendUnauthorizedResponse(httpContext, "Token Expired");
                        return;
                    }

                    await _nextState(httpContext);
                }
                else
                {
                    await SendBadRequestResponse(httpContext, "URL Is Not Valid");
                }
            }
            catch (Exception ex)
            {
                await SendInternalServerErrorResponse(httpContext, ex.Message);
            }
        }

        private async Task SendUnauthorizedResponse(HttpContext context, string message)
        {
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync($"{{\"error\": \"{message}\"}}");
        }

        private async Task SendBadRequestResponse(HttpContext context, string message)
        {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync($"{{\"error\": \"{message}\"}}");
        }

        private async Task SendInternalServerErrorResponse(HttpContext context, string message)
        {
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync($"{{\"error\": \"{message}\"}}");
        }
    }
}