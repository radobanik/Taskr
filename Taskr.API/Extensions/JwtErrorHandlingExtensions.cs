using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;

namespace Taskr.API.Extensions;

public static class JwtErrorHandlingExtensions
{
    public static JwtBearerOptions ConfigureErrorHandling(this JwtBearerOptions options)
    {
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";

                var problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Unauthorized",
                    Detail = "Authentication is required to access this resource.",
                    Instance = context.Request.Path,
                };

                problemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
                problemDetails.Extensions["timestamp"] = DateTime.UtcNow;

                if (!string.IsNullOrEmpty(context.ErrorDescription))
                {
                    problemDetails.Extensions["authError"] = context.ErrorDescription;
                }

                await context.Response.WriteAsJsonAsync(problemDetails);
            },

            OnForbidden = async context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";

                var problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status403Forbidden,
                    Title = "Forbidden",
                    Detail = "You do not have permission to access this resource.",
                    Instance = context.Request.Path,
                };

                problemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
                problemDetails.Extensions["timestamp"] = DateTime.UtcNow;

                await context.Response.WriteAsJsonAsync(problemDetails);
            },

            OnAuthenticationFailed = context =>
            {
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILogger<Program>>();

                logger.LogWarning(context.Exception,
                    "Authentication failed: {Message}",
                    context.Exception.Message);

                return Task.CompletedTask;
            }
        };

        return options;
    }
}