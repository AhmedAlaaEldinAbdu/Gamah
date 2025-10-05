using GradeX.Application.Common.Exceptions;
using GradeX.Application.Common.Models;

namespace GradeX.Api.Middlewares;

public static class ExceptionDetails
{
    public static Error GetExceptionDetails(Exception exception)
    {
        return exception switch
        {
            RegaValidationException validationException => new Error
            {
                Status = StatusCodes.Status400BadRequest,
                Type = "Validation Error",
                Title = "Validation error",
                Detail = "One or more validation errors occurred",
                ValidationErrors = validationException.Errors
            },

            UnauthorizedAccessException => new Error
            {
                Status = StatusCodes.Status401Unauthorized,
                Type = "Authorization Error",
                Title = "Unauthorized access",
                Detail = "You are not authorized to access this resource"
            },

            KeyNotFoundException => new Error
            {
                Status = StatusCodes.Status404NotFound,
                Type = "Resource Error",
                Title = "Resource not found",
                Detail = "The requested resource could not be found"
            },

            NotImplementedException => new Error
            {
                Status = StatusCodes.Status501NotImplemented,
                Type = "Feature Error",
                Title = "Not implemented",
                Detail = "The requested functionality is not implemented"
            },

            TimeoutException => new Error
            {
                Status = StatusCodes.Status408RequestTimeout,
                Type = "Timeout Error",
                Title = "Request timeout",
                Detail = "The request took too long to process"
            },

            ArgumentNullException => new Error
            {
                Status = StatusCodes.Status400BadRequest,
                Type = "Argument Error",
                Title = "Invalid argument",
                Detail = "A required argument was null"
            },

            ArgumentException => new Error
            {
                Status = StatusCodes.Status400BadRequest,
                Type = "Argument Error",
                Title = "Invalid argument",
                Detail = "An argument provided was invalid"
            },

            InvalidOperationException => new Error
            {
                Status = StatusCodes.Status409Conflict,
                Type = "Operation Error",
                Title = "Invalid operation",
                Detail = "The operation is not allowed in the current state"
            },

            FormatException => new Error
            {
                Status = StatusCodes.Status400BadRequest,
                Type = "Format Error",
                Title = "Invalid format",
                Detail = "The format of the input is incorrect"
            },

            DivideByZeroException => new Error
            {
                Status = StatusCodes.Status400BadRequest,
                Type = "Math Error",
                Title = "Division by zero",
                Detail = "Attempted to divide by zero"
            },

            _ => new Error
            {
                Status = StatusCodes.Status500InternalServerError,
                Type = "Internal Server Error",
                Title = "Server error",
                Detail = exception.Message
            }
        };
    }
}