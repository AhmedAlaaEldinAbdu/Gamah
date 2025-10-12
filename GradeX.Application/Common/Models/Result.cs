//using System.Diagnostics.CodeAnalysis;
//using System.Text.Json.Serialization;

//namespace GradeX.Application.Common.Models;

//public class Result
//{
//    [JsonConstructor]
//    public Result(bool isSuccess, Error error)
//    {
//        if (isSuccess && error != Error.None)
//        {
//            throw new InvalidOperationException("A successful result cannot have an error.");
//        }

//        if (!isSuccess && error == Error.None)
//        {
//            throw new InvalidOperationException("A failure result must have an error.");
//        }

//        IsSuccess = isSuccess;
//        Error = error;
//    }

//    [JsonPropertyName("succeeded")]
//    public bool IsSuccess { get; }

//    [JsonPropertyName("error")]
//    public Error Error { get; }

//    public static Result Success() => new(true, Error.None);
//    public static Result Failure(Error error) => new(false, error);
//    public static Result Failure(int status, string code, string message) =>
//        new(false, new Error
//        {
//            Status = status,
//            Type = "Error",
//            Title = "Operation Failed",
//            Detail = message
//        });

//    public static Result Failure(string status, IDictionary<string, string[]> errors) =>
//        new(false, Error.ValidationFailed(errors));

//    public static Result<TValue> Success<TValue>(TValue data) => new(data, true, Error.None);
//    public static Result<TValue> Failure<TValue>(Error error) => new(default, false, error);
//    public static Result<TValue> Create<TValue>(TValue data) =>
//        data is not null ? Success(data) : Failure<TValue>(Error.NullValue);
//}

//public class Result<TValue> : Result
//{
//    private readonly TValue? _data;

//    [JsonConstructor]
//    public Result(TValue? data, bool isSuccess, Error error)
//        : base(isSuccess, error)
//    {
//        _data = data;
//    }

//    [NotNull]
//    [JsonIgnore] // أهم تغيير: تجاهل هذه الproperty في التسلسل
//    public TValue Data => IsSuccess
//        ? _data!
//        : throw new InvalidOperationException("The value of a failure result cannot be accessed.");

//    // إضافة property جديدة آمنة للتسلسل
//    [JsonPropertyName("data")]
//    public TValue? SafeData => IsSuccess ? _data : default;

//    public static implicit operator Result<TValue>(TValue data) => Create(data);
//}