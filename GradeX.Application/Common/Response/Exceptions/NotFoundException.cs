namespace GradeX.Application.Common.Response.Exceptions
{
    /// <summary>
    /// Represents an exception thrown when a requested resource is not found.
    /// </summary>
    public class NotFoundException : ApplicationException
    {
        /// <summary>
        /// Initializes a new instance of the NotFoundException class with a custom message.
        /// </summary>
        /// <param name="message">The error message describing the resource that was not found.</param>
        public NotFoundException(string message)
            : base(Status.NotFound,  

            new Error(
                message,
                code: "NOT_FOUND",
                type: "NotFoundError",
                details: new List<details>()
            )
            )
        {
        }
    }
}
