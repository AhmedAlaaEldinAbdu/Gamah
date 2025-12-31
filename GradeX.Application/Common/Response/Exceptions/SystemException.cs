namespace GradeX.Application.Common.Response.Exceptions
{
    /// <summary>
    /// Represents a system-level exception, initialized with a list of errors and an optional inner exception.
    /// </summary>
    public class SystemException : ApplicationException
    {
        /// <summary>
        /// Initializes a new instance of the SystemException class with a list of errors and an optional inner exception.
        /// </summary>
        /// <param name="errors">A list of errors associated with the exception.</param>
        /// <param name="ex">The inner exception that caused this exception.</param>
        public SystemException(Error errors, Exception ex)
            : base(Status.InternalServerError, errors, ex)
        {
        }
        public SystemException(string message, Exception ex)
     : base(
         Status.InternalServerError,
         new Error(
             message,
             code: "SERVER_ERROR",
             type: "ServerError",
             details: new List<details>
             {
                new details
                {
                    message = ex.Message
                }
             }),
         ex)
        {
        }
    }
}
