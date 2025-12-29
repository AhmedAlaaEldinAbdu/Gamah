namespace GradeX.Application.Common.Response
{
    public class TeacherResponseResult<T>
    {
        public bool IsSuccess { get; private set; }
        public string Message { get; private set; } = string.Empty;

        public T? Data { get; private set; }

  

        // ================= SUCCESS =================
        public static TeacherResponseResult<T> Success(T data, string message = "SUCCESS")
        {
            return new TeacherResponseResult<T>
            {
                IsSuccess = true,
                Message = message,
                Data = data
            };
        }

        // ================= VALIDATION =================
  

     
    }
    public class details
    {
        public string parameter { get; set; } = string.Empty;
        public string message { get; set; } = string.Empty;
    }

    // ================= ERROR TYPES =================
}
