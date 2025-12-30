namespace GradeX.Application.Common.Response.Exceptions
{
    /// <summary>
    /// Represents an exception thrown when validation fails.
    /// </summary>
    public class ValidationException : ApplicationException
    {
        /// <summary>
        /// Initializes a new instance of the ValidationException class with a list of validation errors.
        /// </summary>
        /// <param name="errors">A list of validation errors.</param>
        public ValidationException(Error errors)
            : base(Status.InvalidUserInput, errors)
        {

        }

        public ValidationException(List<details> details)
             : base(Status.InvalidUserInput,
            new Error(
                details.Select(x=>x.message).FirstOrDefault(),
                code: "VALIDATION_ERROR",
                type: "ValidationError",
                details: details))
        {
        }

    }
}
