using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Diagnostics.CodeAnalysis;

namespace GradeX.Application.Common.Models;

public class Result
{
    public Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None)
        {
            throw new InvalidOperationException("A successful result cannot have an error.");
        }

        if (!isSuccess && error == Error.None)
        {
            throw new InvalidOperationException("A failure result must have an error.");
        }

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }
    public Error Error { get; }

    public static Result Success() => new(true, Error.None);
    public static Result Failure(Error error) => new(false, error);
    public static Result Failure(int status, string code, string message) =>
        new(false, new Error
        {
            Status = status,
            Type = "Error",
            Title = "Operation Failed",
            Detail = message
        });

    public static Result Failure(string status, IDictionary<string, string[]> errors) =>
        new(false, Error.ValidationFailed(errors));

    public static Result<TValue> Success<TValue>(TValue data) => new(data, true, Error.None);
    public static Result<TValue> Failure<TValue>(Error error) => new(default, false, error);
    public static Result<TValue> Create<TValue>(TValue data) =>
        data is not null ? Success(data) : Failure<TValue>(Error.NullValue);
}

public class Result<TValue> : Result
{
    private readonly TValue _data;

    public Result(TValue data, bool isSuccess, Error error)
        : base(isSuccess, error)
    {
        _data = data;
    }

    [NotNull]
    public TValue Data => IsSuccess
        ? _data!
        : throw new InvalidOperationException("The value of a failure result cannot be accessed.");

    public static implicit operator Result<TValue>(TValue data) => Create(data);
}
