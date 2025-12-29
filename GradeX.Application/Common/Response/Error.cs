namespace GradeX.Application.Common.Response
{
    /// <summary>
    /// Class for capturing errors in the API response.
    /// </summary>
    public class Error
    {
        /// <summary>
        /// Status code for the error.
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        /// The error message.
        /// </summary>
        public string message { get; set; }

        /// <summary>
        /// Default constructor.
        /// </summary>
  
        public string? code { get; private set; }
        public string? type { get; private set; }
        public List<details>? details { get; private set; }
        public Error() { }

        /// <summary>
        /// Constructor with a status code enum and error message.
        /// </summary>
        public Error(Status statusCode, string errorMessage)
        {
            StatusCode = (int)statusCode;
            message = errorMessage;
            code = 
        }

        /// <summary>
        /// Constructor with a status code integer and error message.
        /// </summary>
        public Error(int statusCode, string errorMessage)
        {
            StatusCode = statusCode;
            ErrorMessage = errorMessage;
        }
    }
}
