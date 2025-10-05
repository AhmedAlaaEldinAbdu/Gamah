
namespace GradeX.Application.Common.Exceptions
{
    public class BusinessValidationException : Exception
    {
        public IReadOnlyDictionary<string, string[]> Errors { get; }

        public BusinessValidationException(string message) : base(message)
        {
            Errors = new Dictionary<string, string[]>();
        }

        public BusinessValidationException(string message, Dictionary<string, string[]> errors)
            : base(message)
        {
            Errors = errors;
        }
    }
}
