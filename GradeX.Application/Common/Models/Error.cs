using Microsoft.AspNetCore.Http;

namespace GradeX.Application.Common.Models;
public record Error
{
    public int Status { get; init; }
    public string Type { get; init; }
    public string Title { get; init; }
    public string Detail { get; init; }
    public IDictionary<string, string[]> ValidationErrors { get; init; }

    // Private constructor ensures controlled instantiation via factory methods
    private Error(int status, string type, string title, string detail, IDictionary<string, string[]> validationErrors = null)
    {
        Status = status;
        Type = type;
        Title = title;
        Detail = detail;
        ValidationErrors = validationErrors;
    }

    // Parameterless constructor for serialization (JSON deserialization)
    public Error() { }

    // ✅ Common Errors
    public static readonly Error None = null;
    public static readonly Error NullValue = new(StatusCodes.Status400BadRequest, "Bad Request", "Null value provided", "A required value was null.");

    // ✅ Standard HTTP Errors
    public static Error BadRequest(string detail) =>
        new(StatusCodes.Status400BadRequest, "BadRequest", "Invalid request", detail);

    public static Error Unauthorized(string detail) =>
        new(StatusCodes.Status401Unauthorized, "Unauthorized", "User is not authorized", detail);

    public static Error NotFound(string detail) =>
        new(StatusCodes.Status404NotFound, "NotFound", "Resource not found", detail);

    public static Error Conflict(string detail) =>
        new(StatusCodes.Status409Conflict, "Conflict", "Operation resulted in a conflict", detail);

    public static Error InternalServerError(string detail) =>
        new(StatusCodes.Status500InternalServerError, "ServerError", "An unexpected error occurred", detail);


    public static Error ValidationFailed(IDictionary<string, string[]> validationErrors) =>
        new(StatusCodes.Status400BadRequest, "ValidationFailure", "Invalid data", "One or more validation errors occurred", validationErrors);
}

