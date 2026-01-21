using GradeX.Application.Common.Response;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Net;
using ApplicationException = GradeX.Application.Common.Response.Exceptions.ApplicationException;

namespace GradeX.Api.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var settings = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver
            {
                NamingStrategy = new CamelCaseNamingStrategy()
            }
        };

        try
        {
            await _next(context);
        }

        //Application Exceptions (Business / Validation / Auth)
        catch (ApplicationException ex)
        {
            _logger.LogWarning(ex, "Application exception occurred.");
            context.Response.StatusCode = ex.StatusCode;

            context.Response.ContentType = "application/json";

            var response = new ApiResponse<object>(ex.Error);

            await context.Response.WriteAsync(
                JsonConvert.SerializeObject(response, settings));
        }

        //Unauthorized Access
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access attempt.");

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;

            var response = new ApiResponse<object>(
                new Error(
                    ex.Message,
                    "UNAUTHORIZED",
                    "AuthenticationError",
                    details: new List<details>()
                )
            );

            await context.Response.WriteAsync(
                JsonConvert.SerializeObject(response, settings));
        }

        //System Exceptions
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled server exception.");

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = new ApiResponse<object>(
                new Error(
                    "An unexpected error occurred. Please contact support.",
                    "SERVER_ERROR",
                    "ServerError",
                    details: new List<details>()
                )
            );

            await context.Response.WriteAsync(
                JsonConvert.SerializeObject(response, settings));
        }
    }
}