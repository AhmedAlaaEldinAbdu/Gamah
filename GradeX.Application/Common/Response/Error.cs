namespace GradeX.Application.Common.Response
{
    /// <summary>
    /// Class for capturing errors in the API response.
    /// </summary>
    public class Error
    {
   
        public string message { get; set; }
        public string? code { get; private set; }
        public string? type { get; private set; }
        public List<details>? details { get; private set; }
        public Error() { }

     
        public Error( string message, string code, string type, List<details>? details)
        {
            this.message = message;
            this.code = code;
            this.type = type;
            this.details = details;
        }
    }
}
