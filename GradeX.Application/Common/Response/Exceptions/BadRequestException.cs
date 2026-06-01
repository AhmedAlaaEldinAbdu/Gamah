// BadRequestException.cs
namespace GradeX.Application.Common.Response.Exceptions
{
    public class BadRequestException : ApplicationException
    {
        public BadRequestException(string message)
            : base(
                Status.BadRequest,
                new Error(
                    message,
                    code: "BAD_REQUEST",
                    type: "BadRequestError",
                    details: new List<details>()))
        {
        }
    }
}