using FluentValidation.Results;

namespace GradeX.Application.Common.Exceptions;

public class RegaValidationException : Exception
{
    public RegaValidationException()
        : base("One or more validation failures have occurred.")
    {
        Errors = new Dictionary<string, string[]>();
    }
    public RegaValidationException(string message)
        : base(message)
    {
        Errors = new Dictionary<string, string[]>();
    }
    public RegaValidationException(IEnumerable<ValidationFailure> failures)
        : this()
    {
        Errors = failures
            .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
            .ToDictionary(failureGroup => failureGroup.Key, failureGroup => failureGroup.ToArray());
    }

    public IDictionary<string, string[]> Errors { get; }
}
