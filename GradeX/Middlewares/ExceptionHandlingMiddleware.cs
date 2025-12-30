using GradeX.Application.Common.Response;
using GradeX.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Net;
using ApplicationException = GradeX.Application.Common.Response.Exceptions.ApplicationException;
using SystemException = GradeX.Application.Common.Response.Exceptions.SystemException;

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

        var routeData = context.GetRouteData();

        string controllerName = routeData?.Values["controller"]?.ToString();

        string actionName = routeData?.Values["action"]?.ToString();

        try
        {
            await _next(context);
        }
        catch (ApplicationException ex)
        {
            context.Response.ContentType = "application/json";

            context.Response.StatusCode = (int)ex.StatusCode;

            var response = new ApiResponse<object>( ex.Error);

            if (ex is SystemException sysExp)
            {
            }
            await context.Response.WriteAsync(JsonConvert.SerializeObject(response, settings));
        }
        catch (Exception ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            var response = new ApiResponse<object>( 


                new Error( ex.InnerException != null ? ex.InnerException.Message : ex.Message, "SERVER_ERROR", "ServerError", details: new List<details>())
            );
            await context.Response.WriteAsync(JsonConvert.SerializeObject(response, settings));
        }
    }

}

