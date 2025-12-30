using Error = GradeX.Application.Common.Response.Error;
namespace GradeX.Application.Common.Response.Exceptions
{
    /// <summary>
    /// Represents an exception thrown when a requested resource is not found.
    /// </summary>
    public class ForbiddenException : ApplicationException
    {
        /// <summary>
        /// Initializes a new instance of the NotFoundException class with a custom message.
        /// </summary>
        /// <param name="message">The error message describing the resource that was not found.</param>
        public ForbiddenException(string message)
     : base(
         Status.Forbidden,
       
            new Error(
                message,
                code: "FORBIDDEN",
                type: "AuthorizationError",
                details: new List<details>()
            )
         
     )
        {
        }

    }
}
