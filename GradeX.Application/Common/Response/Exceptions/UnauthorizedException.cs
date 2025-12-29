namespace GradeX.Application.Common.Response.Exceptions
{
    /// <summary>
    /// Represents an exception thrown when a requested resource is not found.
    /// </summary>
    public class UnauthenticatedException : ApplicationException
    {
        /// <summary>
        /// Initializes a new instance of the NotFoundException class with a custom message.
        /// </summary>
        /// <param name="message">The error message describing the resource that was not found.</param>
        public UnauthenticatedException(string message)
            : base(Status.Unauthorized, 
            new Error(
                message,
                code: "UNAUTHENTICATED",
                type: "AuthenticationError",
                details: new List<details>()
            ) )
        {
        }
    }
}
