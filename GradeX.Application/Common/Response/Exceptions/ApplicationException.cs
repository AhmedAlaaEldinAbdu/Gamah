using GradeX.Application.Common.Response;

namespace GradeX.Application.Common.Response.Exceptions
{
    public class ApplicationException : Exception
    {
        public int StatusCode { get; }
        public Error Error { get; }


        public ApplicationException(
            string type,
            List<details>? details,
            Status status,
            string message,
            string? code = null,
            Exception? innerException = null)
            : base(message, innerException)
        {
            StatusCode = (int)status;
            Error = new Error(message, code, type, details);
            
        }

        public ApplicationException(
            Status status,
            Error error,
            Exception? innerException = null)
            : base("Application exception occurred", innerException)
        {
            StatusCode = (int)status;
            Error = error;
        }
    }
}
