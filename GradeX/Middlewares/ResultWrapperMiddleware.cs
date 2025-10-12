using Ardalis.Result;
using GradeX.Application.Common.Models;
using System;
using System.Text.Json;

namespace GradeX.Api.Middlewares;
public class ResultWrapperMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    public ResultWrapperMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // ✅ Bypass middleware for file downloads
        if (context.Request.Path.Value.Contains("/Attachments/download", StringComparison.OrdinalIgnoreCase) ||
            context.Request.Path.Value.Contains("/download-license-pdf", StringComparison.OrdinalIgnoreCase) ||
            context.Request.Path.Value.Contains("/download-qrCode", StringComparison.OrdinalIgnoreCase) ||
            context.Request.Path.Value.Contains("/ExportLicenses", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        var originalBodyStream = context.Response.Body;
        await using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            await _next(context);

            // ✅ Check if response is already started or has an error status
            if (context.Response.HasStarted || context.Response.StatusCode >= 400)
            {
                context.Response.Body = originalBodyStream;
                return;
            }

            // ✅ Ensure responseBody is readable before accessing it
            if (!responseBody.CanRead)
            {
                context.Response.Body = originalBodyStream;
                return;
            }

            // Read the response and wrap it in a success result
            responseBody.Seek(0, SeekOrigin.Begin);
            var bodyText = await new StreamReader(responseBody).ReadToEndAsync();
            if (string.IsNullOrWhiteSpace(bodyText))
            {
                bodyText = "{}"; // Assign an empty JSON object if the response body is empty
            }
            var body = JsonSerializer.Deserialize<object>(bodyText);

            var result = Result.Success(body);

            // Reset response body to original stream and write wrapped response
            context.Response.Body = originalBodyStream;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(result);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Exception occurred: {Message}", exception.Message);

            var error = ExceptionDetails.GetExceptionDetails(exception);
            var result = Result.Error(error.ToString());

            context.Response.StatusCode = error.Status;

            await context.Response.WriteAsJsonAsync(result);
        }
    }
}
