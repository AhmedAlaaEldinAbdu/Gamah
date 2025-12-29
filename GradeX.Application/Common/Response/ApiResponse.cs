namespace GradeX.Application.Common.Response
{
    
        /// <summary>
        /// The class for wrapping response objects.
        /// </summary>
        /// <typeparam name="T">Wrapped object type</typeparam>
        public class ApiResponse<T>
        {
            /// <summary>
            /// Indicates if the response is successful (no errors).
            /// </summary>

            /// <summary>
            /// Data returned in the response, can be a paginated or non-paginated object.
            /// </summary>

            /// <summary>
            /// A list of errors if the response failed.
            /// </summary>
            public Error Error { get; set; }

            /// <summary>
            /// Parameterless constructor for deserialization.
            /// </summary>
            public ApiResponse() { }

            /// <summary>
            /// Constructor for paginated data response.
            /// </summary>

            /// <summary>
            /// Constructor for non-paginated data response.
            /// </summary>
            public ApiResponse( Error error = null)
            {
                Error = error;
            }
        
    }

}
